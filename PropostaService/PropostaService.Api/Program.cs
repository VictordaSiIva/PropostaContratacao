using PropostaService.Core.Application;
using PropostaService.Core.Domain;
using PropostaService.Api.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Injeção de Dependência - Arquitetura Hexagonal
// Usando Singleton para o repositório em memória para manter os dados durante a execução
builder.Services.AddSingleton<IPropostaRepository, InMemoryPropostaRepository>();
builder.Services.AddScoped<IPropostaAppService, PropostaAppService>();

var app = builder.Build();

if (app.Environment.IsDevelopment() || true) // Forçando para o ambiente de teste
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
