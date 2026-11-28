# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["TaskMind.sln", "./"]
COPY ["src/TaskMind.API/TaskMind.API.csproj", "src/TaskMind.API/"]
COPY ["src/TaskMind.Application/TaskMind.Application.csproj", "src/TaskMind.Application/"]
COPY ["src/TaskMind.Domain/TaskMind.Domain.csproj", "src/TaskMind.Domain/"]
COPY ["src/TaskMind.Infrastructure/TaskMind.Infrastructure.csproj", "src/TaskMind.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "src/TaskMind.API/TaskMind.API.csproj"

# Copy all source files
COPY . .

# Build and publish
WORKDIR "/src/src/TaskMind.API"
RUN dotnet build "TaskMind.API.csproj" -c Release -o /app/build
RUN dotnet publish "TaskMind.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Install curl for healthcheck
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Copy published files
COPY --from=build /app/publish .

# Environment variables (can be overridden)
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:5062
ENV PORT=5062
ENV HOST=0.0.0.0

# Expose port
EXPOSE 5062

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=10s --retries=3 \
    CMD curl -f http://localhost:5062/health || exit 1

# Run the application
ENTRYPOINT ["dotnet", "TaskMind.API.dll"]
