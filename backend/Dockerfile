# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app

EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy shared build configuration
COPY ["Directory.Build.props", "."]

# Copy project files
COPY ["ServiceAdviceManagement.API/ServiceAdviceManagement.API.csproj", "ServiceAdviceManagement.API/"]
COPY ["ServiceAdviceManagement.Application/ServiceAdviceManagement.Application.csproj", "ServiceAdviceManagement.Application/"]
COPY ["ServiceAdviceManagement.Domain/ServiceAdviceManagement.Domain.csproj", "ServiceAdviceManagement.Domain/"]
COPY ["ServiceAdviceManagement.Infrastructure/ServiceAdviceManagement.Infrastructure.csproj", "ServiceAdviceManagement.Infrastructure/"]

# Restore NuGet dependencies
RUN dotnet restore "ServiceAdviceManagement.API/ServiceAdviceManagement.API.csproj"

# Copy remaining source code
COPY . .

# Build the API and its dependencies
WORKDIR "/src/ServiceAdviceManagement.API"
RUN dotnet build "ServiceAdviceManagement.API.csproj" -c $BUILD_CONFIGURATION -o /app/build --no-restore

# Publish stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "ServiceAdviceManagement.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish --no-restore /p:UseAppHost=false

# Production runtime stage
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "ServiceAdviceManagement.API.dll"]
