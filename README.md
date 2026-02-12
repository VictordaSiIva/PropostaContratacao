# Desafio Técnico INDT - Arquitetura Hexagonal

Este projeto implementa um sistema de gerenciamento de propostas de seguro e contratações, utilizando **Arquitetura Hexagonal**, **DDD** e **Microserviços** com **.NET 8**.

## Arquitetura da Solução

A solução foi dividida em dois microserviços principais, cada um seguindo o padrão de Portas e Adaptadores:

1.  **PropostaService**: Gerencia o ciclo de vida das propostas (Criação, Listagem, Aprovação/Rejeição).
2.  **ContratacaoService**: Gerencia a formalização da contratação, validando o status da proposta via comunicação síncrona (HTTP) com o PropostaService.

### Princípios Aplicados
- **Arquitetura Hexagonal**: Separação clara entre a lógica de negócio (Core) e detalhes de infraestrutura (Adapters).
- **DDD (Domain-Driven Design)**: Modelagem focada no domínio, com entidades ricas e regras de negócio centralizadas.
- **SOLID**: Princípios de design para garantir código manutenível e testável.
- **Clean Code**: Nomenclatura clara, funções pequenas e responsabilidades bem definidas.

## Tecnologias Utilizadas
- **Linguagem**: C# (.NET 8)
- **Framework Web**: ASP.NET Core Web API
- **Testes**: xUnit, Moq, FluentAssertions
- **Containerização**: Docker & Docker Compose
- **Documentação**: Swagger (OpenAPI)

## Como Executar

### Pré-requisitos
- Docker e Docker Compose
- .NET 8 SDK (opcional, para execução local sem Docker)

### Executando com Docker Compose
Na raiz do projeto, execute:
```bash
docker-compose up --build
```
Os serviços estarão disponíveis em:
- **PropostaService**: `http://localhost:5000/swagger`
- **ContratacaoService**: `http://localhost:5001/swagger`

### Executando Testes
Para executar os testes unitários de ambos os serviços:
```bash
# PropostaService
cd PropostaService && dotnet test

# ContratacaoService
cd ContratacaoService && dotnet test
```

## Estrutura do Projeto
```text
├── PropostaService
│   ├── src
│   │   ├── Core (Domain & Application)
│   │   └── Infrastructure (Adapters & Config)
│   └── tests
├── ContratacaoService
│   ├── src
│   │   ├── Core (Domain & Application)
│   │   └── Infrastructure (Adapters & Config)
│   └── tests
└── docker-compose.yml
```

## Diferenciais Implementados
- **Comunicação entre Microserviços**: Implementação de cliente HTTP resiliente.
- **Testes Automatizados**: Cobertura de lógica de negócio e casos de uso.
- **Containerização Completa**: Pronto para deploy em ambientes de nuvem.
- **Arquitetura Desacoplada**: Facilidade para trocar o banco de dados (atualmente em memória para facilitar o teste) por PostgreSQL/SQL Server apenas implementando um novo adaptador.
