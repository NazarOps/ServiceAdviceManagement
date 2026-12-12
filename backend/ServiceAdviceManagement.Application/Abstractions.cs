using ServiceAdviceManagement.Domain.Entities;

namespace ServiceAdviceManagement.Application;

public interface IStore
{
    IQueryable<ServiceAdvice> Advice { get; }
    IQueryable<Engine> Engines { get; }
    IQueryable<User> Users { get; }
    IQueryable<Dealership> Dealerships { get; }
    IQueryable<ServiceReport> Reports { get; }
    IQueryable<AdviceEvent> Events { get; }
    void Add<T>(T entity) where T : class;
    Task SaveAsync(CancellationToken cancellationToken);
}

public sealed class RequestException(int statusCode, string message,
    Dictionary<string, string[]>? errors = null) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public Dictionary<string, string[]>? Errors { get; } = errors;
}

public sealed record CurrentUser(Guid Id, string UserName, string Role, Guid? DealershipId);

public static class Roles
{
    public const string Analyst = "Analyst";
    public const string Manager = "DealerManager";
    public const string Technician = "Technician";
}
