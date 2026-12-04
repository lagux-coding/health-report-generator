# Build stage (.NET 10)
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["CTMEDTECH.api/CTMEDTECH.api.csproj", "CTMEDTECH.api/"]
RUN dotnet restore "CTMEDTECH.api/CTMEDTECH.api.csproj"

# Copy source and publish
COPY CTMEDTECH.api/ CTMEDTECH.api/
WORKDIR "/src/CTMEDTECH.api"
RUN dotnet publish "CTMEDTECH.api.csproj" -c Release -o /app/publish --no-restore

# Runtime stage (lightweight Alpine)
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app

# Install curl for healthcheck and icu-libs for globalization/PostgreSQL compatibility
RUN apk add --no-cache curl icu-libs

ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:5224

EXPOSE 5224

HEALTHCHECK --interval=30s --timeout=3s --start-period=10s --retries=3 \
  CMD curl -fsS http://localhost:5224/api/health || exit 1

ENTRYPOINT ["dotnet", "CTMEDTECH.api.dll"]
