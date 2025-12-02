FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY DeveloperStore.sln ./
COPY src/Api/DeveloperStore.Api.csproj src/Api/
COPY src/Application/DeveloperStore.Application.csproj src/Application/
COPY src/Domain/DeveloperStore.Domain.csproj src/Domain/
COPY src/Infrastructure/DeveloperStore.Infrastructure.csproj src/Infrastructure/
COPY tests/UnitTests/DeveloperStore.UnitTests.csproj tests/UnitTests/
COPY tests/IntegrationTests/DeveloperStore.IntegrationTests.csproj tests/IntegrationTests/

RUN dotnet restore

COPY . .

RUN dotnet publish src/Api/DeveloperStore.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 80

ENV ASPNETCORE_URLS=http://+:80

ENTRYPOINT ["dotnet", "DeveloperStore.Api.dll"]


