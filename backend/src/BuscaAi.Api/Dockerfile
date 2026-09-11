FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY BuscaAi.slnx .
COPY src/BuscaAi.Domain/BuscaAi.Domain.csproj src/BuscaAi.Domain/
COPY src/BuscaAi.Application/BuscaAi.Application.csproj src/BuscaAi.Application/
COPY src/BuscaAi.Infrastructure/BuscaAi.Infrastructure.csproj src/BuscaAi.Infrastructure/
COPY src/BuscaAi.Api/BuscaAi.Api.csproj src/BuscaAi.Api/
COPY tests/BuscaAi.Tests/BuscaAi.Tests.csproj tests/BuscaAi.Tests/
RUN dotnet restore src/BuscaAi.Api/BuscaAi.Api.csproj

COPY . .
RUN dotnet publish src/BuscaAi.Api/BuscaAi.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

USER app

ENTRYPOINT ["dotnet", "BuscaAi.Api.dll"]
