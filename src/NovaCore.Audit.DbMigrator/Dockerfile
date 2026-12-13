# Build from the repository root:
#   docker build -f src/NovaCore.Audit.DbMigrator/Dockerfile --secret id=nuget_token,env=NUGET_TOKEN .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY ["Directory.Build.props", "Directory.Packages.props", "global.json", "nuget.config", "./"]
COPY ["src/NovaCore.Audit.Application/NovaCore.Audit.Application.csproj", "src/NovaCore.Audit.Application/"]
COPY ["src/NovaCore.Audit.Domain/NovaCore.Audit.Domain.csproj", "src/NovaCore.Audit.Domain/"]
COPY ["src/NovaCore.Audit.Infrastructure/NovaCore.Audit.Infrastructure.csproj", "src/NovaCore.Audit.Infrastructure/"]
COPY ["src/NovaCore.Audit.Persistence/NovaCore.Audit.Persistence.csproj", "src/NovaCore.Audit.Persistence/"]
COPY ["src/NovaCore.Audit.DbMigrator/NovaCore.Audit.DbMigrator.csproj", "src/NovaCore.Audit.DbMigrator/"]

# The feed credential only exists during this step and is never stored in a layer
RUN --mount=type=secret,id=nuget_token     env "NuGetPackageSourceCredentials_github-nova=Username=docker;Password=$(cat /run/secrets/nuget_token)"     dotnet restore "src/NovaCore.Audit.DbMigrator/NovaCore.Audit.DbMigrator.csproj"

COPY src/ src/

RUN dotnet publish "src/NovaCore.Audit.DbMigrator/NovaCore.Audit.DbMigrator.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "NovaCore.Audit.DbMigrator.dll"]
