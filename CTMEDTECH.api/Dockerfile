FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:5280
EXPOSE 5280

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["CTMEDTECH.api/CTMEDTECH.api.csproj", "CTMEDTECH.api/"]
RUN dotnet restore "CTMEDTECH.api/CTMEDTECH.api.csproj"
COPY . .
WORKDIR "/src/CTMEDTECH.api"
RUN dotnet build "CTMEDTECH.api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "CTMEDTECH.api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CTMEDTECH.api.dll"]
