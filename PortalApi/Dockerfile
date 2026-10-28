FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY global.json .
COPY Application/Application.csproj Application/
COPY Contracts/Contracts.csproj Contracts/
COPY Domain/Domain.csproj Domain/
COPY Infrastructure/Infrastructure.csproj Infrastructure/
COPY PortalApi/PortalApi.csproj PortalApi/
RUN dotnet restore PortalApi/PortalApi.csproj

COPY Application/ Application/
COPY Contracts/ Contracts/
COPY Domain/ Domain/
COPY Infrastructure/ Infrastructure/
COPY PortalApi/ PortalApi/
RUN dotnet publish PortalApi/PortalApi.csproj -c Release --no-restore -o /app /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "PortalApi.dll"]
