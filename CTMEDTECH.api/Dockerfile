# Build stage (.NET 10)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["CTMEDTECH.api/CTMEDTECH.api.csproj", "CTMEDTECH.api/"]
RUN dotnet restore "CTMEDTECH.api/CTMEDTECH.api.csproj"

# Copy source and publish
COPY CTMEDTECH.api/ CTMEDTECH.api/
WORKDIR "/src/CTMEDTECH.api"
RUN dotnet publish "CTMEDTECH.api.csproj" -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Install curl for healthcheck
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*

# Copy published app
COPY --from=build /app/publish .

# Set environment
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:5224

# Expose port
EXPOSE 5224

# Healthcheck
HEALTHCHECK --interval=30s --timeout=3s --start-period=10s --retries=3 \
  CMD curl -fsS http://localhost:5224/api/health || exit 1

# Run app
ENTRYPOINT ["dotnet", "CTMEDTECH.api.dll"]
