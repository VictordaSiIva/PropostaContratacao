FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copiar arquivos de projeto e restaurar dependências
COPY PropostaService.sln .
COPY PropostaService.Core/PropostaService.Core.csproj PropostaService.Core/
COPY PropostaService.Api/PropostaService.Api.csproj PropostaService.Api/
COPY PropostaService.Tests/PropostaService.Tests.csproj PropostaService.Tests/
RUN dotnet restore

# Copiar tudo e compilar
COPY . .
RUN dotnet publish PropostaService.Api/PropostaService.Api.csproj -c Release -o out

# Estágio final
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .
EXPOSE 80
ENTRYPOINT ["dotnet", "PropostaService.Api.dll"]
