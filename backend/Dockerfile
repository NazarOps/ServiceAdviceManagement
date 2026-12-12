# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app

EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080

# Frontend build stage
FROM node:22-bookworm-slim AS frontend-build
WORKDIR /src/frontend

# Restore npm dependencies
COPY frontend/package.json frontend/package-lock.json ./
RUN npm ci

# Copy and build frontend
COPY frontend/ ./
RUN npm run build

# Backend build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src/backend

# Copy shared build configuration
COPY backend/Directory.Build.props ./

# Copy project files
COPY backend/ServiceAdviceManagement.API/ServiceAdviceManagement.API.csproj ServiceAdviceManagement.API/
COPY backend/ServiceAdviceManagement.Application/ServiceAdviceManagement.Application.csproj ServiceAdviceManagement.Application/
COPY backend/ServiceAdviceManagement.Domain/ServiceAdviceManagement.Domain.csproj ServiceAdviceManagement.Domain/
COPY backend/ServiceAdviceManagement.Infrastructure/ServiceAdviceManagement.Infrastructure.csproj ServiceAdviceManagement.Infrastructure/

# Restore NuGet dependencies
RUN dotnet restore "ServiceAdviceManagement.API/ServiceAdviceManagement.API.csproj"

# Copy backend source code
COPY backend/ ./

# Copy compiled React frontend
COPY --from=frontend-build /src/backend/obj/frontend-dist/ /src/backend/obj/frontend-dist/

# Build the API and its dependencies
WORKDIR /src/backend/ServiceAdviceManagement.API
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