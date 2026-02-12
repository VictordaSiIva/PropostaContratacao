using System;
using System.Threading.Tasks;

namespace ContratacaoService.Core.Domain
{
    public class Contratacao
    {
        public Guid Id { get; private set; }
        public Guid PropostaId { get; private set; }
        public DateTime DataContratacao { get; private set; }

        public Contratacao(Guid propostaId)
        {
            Id = Guid.NewGuid();
            PropostaId = propostaId;
            DataContratacao = DateTime.UtcNow;
        }

        // Construtor para persistência
        private Contratacao() { }
    }

    public interface IContratacaoRepository
    {
        Task AddAsync(Contratacao contratacao);
        Task<Contratacao> GetByPropostaIdAsync(Guid propostaId);
    }

    public interface IPropostaServiceClient
    {
        Task<bool> IsPropostaAprovadaAsync(Guid propostaId);
    }
}
