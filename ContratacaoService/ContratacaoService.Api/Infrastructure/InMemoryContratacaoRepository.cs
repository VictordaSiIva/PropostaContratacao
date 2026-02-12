using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ContratacaoService.Core.Domain;

namespace ContratacaoService.Api.Infrastructure
{
    public class InMemoryContratacaoRepository : IContratacaoRepository
    {
        private readonly List<Contratacao> _contratacoes = new();

        public Task AddAsync(Contratacao contratacao)
        {
            _contratacoes.Add(contratacao);
            return Task.CompletedTask;
        }

        public Task<Contratacao> GetByPropostaIdAsync(Guid propostaId)
        {
            return Task.FromResult(_contratacoes.FirstOrDefault(c => c.PropostaId == propostaId));
        }
    }
}
