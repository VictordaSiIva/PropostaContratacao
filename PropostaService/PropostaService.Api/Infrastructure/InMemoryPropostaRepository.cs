using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PropostaService.Core.Domain;

namespace PropostaService.Api.Infrastructure
{
    public class InMemoryPropostaRepository : IPropostaRepository
    {
        private readonly List<Proposta> _propostas = new();

        public Task AddAsync(Proposta proposta)
        {
            _propostas.Add(proposta);
            return Task.CompletedTask;
        }

        public Task<IEnumerable<Proposta>> GetAllAsync()
        {
            return Task.FromResult(_propostas.AsEnumerable());
        }

        public Task<Proposta> GetByIdAsync(Guid id)
        {
            return Task.FromResult(_propostas.FirstOrDefault(p => p.Id == id));
        }

        public Task UpdateAsync(Proposta proposta)
        {
            var index = _propostas.FindIndex(p => p.Id == proposta.Id);
            if (index != -1)
            {
                _propostas[index] = proposta;
            }
            return Task.CompletedTask;
        }
    }
}
