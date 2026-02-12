FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copiar arquivos de projeto e restaurar dependências
COPY ContratacaoService.sln .
COPY ContratacaoService.Core/ContratacaoService.Core.csproj ContratacaoService.Core/
COPY ContratacaoService.Api/ContratacaoService.Api.csproj ContratacaoService.Api/
COPY ContratacaoService.Tests/ContratacaoService.Tests.csproj ContratacaoService.Tests/
RUN dotnet restore

# Copiar tudo e compilar
COPY . .
RUN dotnet publish ContratacaoService.Api/ContratacaoService.Api.csproj -c Release -o out

# Estágio final
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .
EXPOSE 80
ENTRYPOINT ["dotnet", "ContratacaoService.Api.dll"]
