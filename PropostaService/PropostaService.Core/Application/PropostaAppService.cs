using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PropostaService.Core.Domain;

namespace PropostaService.Core.Application
{
    public record CriarPropostaRequest(string NomeSegurado, decimal ValorPremio);
    public record PropostaResponse(Guid Id, string NomeSegurado, decimal ValorPremio, string Status, DateTime DataCriacao);

    public interface IPropostaAppService
    {
        Task<PropostaResponse> CriarAsync(CriarPropostaRequest request);
        Task<IEnumerable<PropostaResponse>> ListarTodasAsync();
        Task<PropostaResponse> ObterPorIdAsync(Guid id);
        Task AprovarAsync(Guid id);
        Task RejeitarAsync(Guid id);
    }

    public class PropostaAppService : IPropostaAppService
    {
        private readonly IPropostaRepository _repository;

        public PropostaAppService(IPropostaRepository repository)
        {
            _repository = repository;
        }

        public async Task<PropostaResponse> CriarAsync(CriarPropostaRequest request)
        {
            var proposta = new Proposta(request.NomeSegurado, request.ValorPremio);
            await _repository.AddAsync(proposta);
            return MapToResponse(proposta);
        }

        public async Task<IEnumerable<PropostaResponse>> ListarTodasAsync()
        {
            var propostas = await _repository.GetAllAsync();
            var response = new List<PropostaResponse>();
            foreach (var p in propostas)
            {
                response.Add(MapToResponse(p));
            }
            return response;
        }

        public async Task<PropostaResponse> ObterPorIdAsync(Guid id)
        {
            var proposta = await _repository.GetByIdAsync(id);
            return proposta != null ? MapToResponse(proposta) : null;
        }

        public async Task AprovarAsync(Guid id)
        {
            var proposta = await _repository.GetByIdAsync(id);
            if (proposta == null) throw new KeyNotFoundException("Proposta não encontrada.");
            
            proposta.Aprovar();
            await _repository.UpdateAsync(proposta);
        }

        public async Task RejeitarAsync(Guid id)
        {
            var proposta = await _repository.GetByIdAsync(id);
            if (proposta == null) throw new KeyNotFoundException("Proposta não encontrada.");
            
            proposta.Rejeitar();
            await _repository.UpdateAsync(proposta);
        }

        private PropostaResponse MapToResponse(Proposta p)
        {
            return new PropostaResponse(p.Id, p.NomeSegurado, p.ValorPremio, p.Status.ToString(), p.DataCriacao);
        }
    }
}
