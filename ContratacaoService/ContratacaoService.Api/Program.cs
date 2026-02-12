using ContratacaoService.Core.Application;
using ContratacaoService.Core.Domain;
using ContratacaoService.Api.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Injeção de Dependência - Arquitetura Hexagonal
builder.Services.AddSingleton<IContratacaoRepository, InMemoryContratacaoRepository>();
builder.Services.AddScoped<IContratacaoAppService, ContratacaoAppService>();

// Configuração do Cliente HTTP para o PropostaService
builder.Services.AddHttpClient<IPropostaServiceClient, PropostaServiceClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["PropostaService:BaseUrl"] ?? "http://localhost:5000");
});

var app = builder.Build();

if (app.Environment.IsDevelopment() || true)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
