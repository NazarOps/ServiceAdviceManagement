using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ServiceAdviceManagement.API;
using ServiceAdviceManagement.Application;
using ServiceAdviceManagement.Application.Abstractions;
using ServiceAdviceManagement.Application.Commands;
using ServiceAdviceManagement.Application.Commands.Handlers;
using ServiceAdviceManagement.Application.Queries;
using ServiceAdviceManagement.Application.Queries.Handlers;
using ServiceAdviceManagement.Infrastructure;
using ServiceAdviceManagement.Infrastructure.Database;

namespace ServiceAdviceManagement.API;

public partial class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddScoped<AdviceAccess>();
        builder.Services.AddScoped<AdviceWriter>();
        builder.Services.AddScoped<ICommandHandler<CreateAdviceCommand, AdviceResult>, CreateAdviceHandler>();
        builder.Services.AddScoped<IQueryHandler<ListEnginesQuery, IReadOnlyList<EngineDto>>, ListEnginesQueryHandler>();
        builder.Services.AddScoped<IQueryHandler<ListAdviceQuery, Page<AdviceDto>>, ListAdviceQueryHandler>();
        builder.Services.AddScoped<IQueryHandler<GetAdviceQuery, AdviceDto>, GetAdviceQueryHandler>();
        builder.Services.AddScoped<AdviceReadModel>();
        builder.Services.AddScoped<IQueryHandler<GetMetricsQuery, MetricsDto>, GetMetricsQueryHandler>();
        builder.Services.AddScoped<IQueryHandler<GetAdviceEventsQuery, IReadOnlyList<AdviceEventDto>>, GetAdviceEventsQueryHandler>();
        builder.Services.AddScoped<IQueryHandler<GetReportQuery, ServiceReportDto>, GetReportQueryHandler>();
        builder.Services.AddScoped<ICommandHandler<AssignAdviceCommand, AdviceResult>, AssignAdviceCommandHandler>();
        builder.Services.AddScoped<ICommandHandler<StartAdviceCommand, AdviceResult>, StartAdviceCommandHandler>();
        builder.Services.AddScoped<ICommandHandler<CancelAdviceCommand, AdviceResult>, CancelAdviceCommandHandler>();
        builder.Services.AddScoped<ICommandHandler<CloseAdviceCommand, AdviceResult>, CloseAdviceCommandHandler>();
        builder.Services.AddScoped<ICommandHandler<ReportAdviceCommand, AdviceResult>, ReportAdviceCommandHandler>();
        builder.Services.AddScoped<ICommandHandler<ReassignAdviceCommand, AdviceResult>, ReassignAdviceCommandHandler>();
        builder.Services.AddScoped<IQueryHandler<ListTechniciansQuery, IReadOnlyList<TechnicianDto>>, ListTechniciansQueryHandler>();
        builder.Services.AddScoped<ICommandHandler<LoginCommand, LoginResult>, LoginCommandHandler>();
        builder.Services.AddScoped<IQueryHandler<GetCurrentUserQuery, CurrentUser>, GetCurrentUserQueryHandler>();
        builder.Services.AddSingleton(provider => provider.GetRequiredService<IConfiguration>()
            .GetSection("BusinessRules").Get<BusinessRules>() ?? new BusinessRules());
        builder.Services.AddOpenApi();
        builder.Services.AddControllers().AddJsonOptions(options =>
            options.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow);

        builder.Services.AddSingleton<SecurityKey>(provider =>
        {
            var key = provider.GetRequiredService<IConfiguration>()["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(key) && builder.Environment.IsDevelopment())
                key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            if (string.IsNullOrWhiteSpace(key) || Encoding.UTF8.GetByteCount(key) < 64)
                throw new InvalidOperationException("Configure Jwt:Key with at least 64 random characters using secrets or environment variables.");
            return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        });
        builder.Services.AddSingleton<ITokenIssuer, TokenIssuer>();
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme).Configure<SecurityKey>((options, signingKey) =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = TokenIssuer.Issuer,
                ValidateAudience = true,
                ValidAudience = TokenIssuer.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = signingKey,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                NameClaimType = ClaimTypes.Name,
                RoleClaimType = ClaimTypes.Role
            };
            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = context =>
                {
                    var id = context.Principal?.FindFirst("sub")?.Value;
                    var store = context.HttpContext.RequestServices.GetRequiredService<IStore>();
                    var user = Guid.TryParse(id, out var userId)
                        ? store.Users.SingleOrDefault(x => x.Id == userId && x.IsActive) : null;
                    if (user is null) context.Fail("Invalid account.");
                    else context.Principal = new ClaimsPrincipal(new ClaimsIdentity(new[] {
                        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                        new Claim(ClaimTypes.Name, user.UserName), new Claim(ClaimTypes.Role, user.Role),
                        new Claim("dealership_id", user.DealershipId?.ToString() ?? "")
                    }, JwtBearerDefaults.AuthenticationScheme));
                    return Task.CompletedTask;
                }
            };
        });
        builder.Services.AddAuthorization();

        var app = builder.Build();
        _ = app.Services.GetRequiredService<SecurityKey>();
        app.Use(async (context, next) =>
        {
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            if (context.Request.Path.StartsWithSegments("/api")) context.Response.Headers.CacheControl = "no-store";
            try { await next(context); }
            catch (RequestException ex)
            {
                if (ex.Errors is not null)
                    await Results.ValidationProblem(ex.Errors, statusCode: ex.StatusCode, title: ex.Message).ExecuteAsync(context);
                else await Results.Problem(statusCode: ex.StatusCode, title: ex.Message).ExecuteAsync(context);
            }
            catch (BadHttpRequestException)
            {
                await Results.Problem(statusCode: 400, title: "Begäran innehåller ogiltiga eller okända fält.").ExecuteAsync(context);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                app.Logger.LogError(ex, "Request failed: {TraceId}", context.TraceIdentifier);
                await Results.Problem(statusCode: 500, title: "Ett oväntat fel inträffade.",
                    extensions: new Dictionary<string, object?> { ["traceId"] = context.TraceIdentifier }).ExecuteAsync(context);
            }
        });
        if (app.Environment.IsDevelopment()) app.MapOpenApi();
        if (!app.Environment.IsDevelopment() && !app.Environment.IsEnvironment("Testing")) app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.UseDefaultFiles();
        app.UseStaticFiles();
        app.MapFallback((HttpContext context) =>
        {
            if (context.Request.Path.StartsWithSegments("/api")) return Results.NotFound();
            var file = Path.Combine(app.Environment.WebRootPath ?? "wwwroot", "index.html");
            return File.Exists(file) ? Results.File(file, "text/html") : Results.NotFound();
        }).WithMetadata(new HttpMethodMetadata(["GET", "HEAD"]));
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            if (builder.Configuration.GetValue<bool>("Database:MigrateOnStartup")) await db.Database.MigrateAsync();
            if (builder.Configuration.GetValue<bool>("Demo:Seed")) await DemoData.SeedAsync(db);
        }
        app.Run();
    }
}
