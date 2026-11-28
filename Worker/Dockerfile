FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY global.json .
COPY Domain/Domain.csproj Domain/
COPY Contracts/Contracts.csproj Contracts/
COPY Application/Application.csproj Application/
COPY Infrastructure/Infrastructure.csproj Infrastructure/
COPY Worker/Worker.csproj Worker/
RUN dotnet restore Worker/Worker.csproj
COPY Domain/ Domain/
COPY Contracts/ Contracts/
COPY Application/ Application/
COPY Infrastructure/ Infrastructure/
COPY Worker/ Worker/
RUN dotnet publish Worker/Worker.csproj -c Release --no-restore -o /app /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "Worker.dll"]
