using System;

namespace PropostaService.Core.Domain
{
    public enum StatusProposta
    {
        EmAnalise,
        Aprovada,
        Rejeitada
    }

    public class Proposta
    {
        public Guid Id { get; private set; }
        public string NomeSegurado { get; private set; }
        public decimal ValorPremio { get; private set; }
        public StatusProposta Status { get; private set; }
        public DateTime DataCriacao { get; private set; }

        public Proposta(string nomeSegurado, decimal valorPremio)
        {
            if (string.IsNullOrWhiteSpace(nomeSegurado))
                throw new ArgumentException("Nome do segurado é obrigatório.");
            
            if (valorPremio <= 0)
                throw new ArgumentException("Valor do prêmio deve ser maior que zero.");

            Id = Guid.NewGuid();
            NomeSegurado = nomeSegurado;
            ValorPremio = valorPremio;
            Status = StatusProposta.EmAnalise;
            DataCriacao = DateTime.UtcNow;
        }

        // Construtor para persistência
        private Proposta() { }

        public void Aprovar()
        {
            if (Status != StatusProposta.EmAnalise)
                throw new InvalidOperationException("Apenas propostas em análise podem ser aprovadas.");
            
            Status = StatusProposta.Aprovada;
        }

        public void Rejeitar()
        {
            if (Status != StatusProposta.EmAnalise)
                throw new InvalidOperationException("Apenas propostas em análise podem ser rejeitadas.");
            
            Status = StatusProposta.Rejeitada;
        }
    }

    public interface IPropostaRepository
    {
        Task<Proposta> GetByIdAsync(Guid id);
        Task<IEnumerable<Proposta>> GetAllAsync();
        Task AddAsync(Proposta proposta);
        Task UpdateAsync(Proposta proposta);
    }
}
