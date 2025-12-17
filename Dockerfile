# Use the official .NET SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# Copy csproj and restore as distinct layers
COPY DomainEngine/DomainEngine.sln ./
COPY DomainEngine/src/DomainEngine.Core/*.csproj ./DomainEngine/src/DomainEngine.Core/
COPY DomainEngine/src/DomainEngine.Generator/*.csproj ./DomainEngine/src/DomainEngine.Generator/
COPY DomainEngine/src/DomainEngine.CLI/*.csproj ./DomainEngine/src/DomainEngine.CLI/
COPY DomainEngine/src/DomainEngine.Rules/*.csproj ./DomainEngine/src/DomainEngine.Rules/
COPY DomainEngine/src/DomainEngine.Plugins/*.csproj ./DomainEngine/src/DomainEngine.Plugins/
COPY DomainEngine/src/DomainEngine.Orchestrator/*.csproj ./DomainEngine/src/DomainEngine.Orchestrator/
COPY DomainEngine/tests/DomainEngine.Tests/*.csproj ./DomainEngine/tests/DomainEngine.Tests/

RUN dotnet restore DomainEngine/DomainEngine.sln

# Copy everything else and build
COPY . .
WORKDIR /app/DomainEngine/src/DomainEngine.CLI
RUN dotnet publish -c Release -o /app/out

# Build runtime image
FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /app/out .
ENTRYPOINT ["dotnet", "DomainEngine.CLI.dll"]
