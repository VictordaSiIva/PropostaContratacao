using System;
using System.Threading.Tasks;
using ContratacaoService.Core.Domain;

namespace ContratacaoService.Core.Application
{
    public record ContratarRequest(Guid PropostaId);
    public record ContratacaoResponse(Guid Id, Guid PropostaId, DateTime DataContratacao);

    public interface IContratacaoAppService
    {
        Task<ContratacaoResponse> ContratarAsync(ContratarRequest request);
    }

    public class ContratacaoAppService : IContratacaoAppService
    {
        private readonly IContratacaoRepository _repository;
        private readonly IPropostaServiceClient _propostaClient;

        public ContratacaoAppService(IContratacaoRepository repository, IPropostaServiceClient propostaClient)
        {
            _repository = repository;
            _propostaClient = propostaClient;
        }

        public async Task<ContratacaoResponse> ContratarAsync(ContratarRequest request)
        {
            // Validação: Verificar se a proposta está aprovada no PropostaService
            var isAprovada = await _propostaClient.IsPropostaAprovadaAsync(request.PropostaId);
            
            if (!isAprovada)
            {
                throw new InvalidOperationException("A proposta deve estar Aprovada para ser contratada.");
            }

            // Verificar se já existe contratação para esta proposta
            var existente = await _repository.GetByPropostaIdAsync(request.PropostaId);
            if (existente != null)
            {
                throw new InvalidOperationException("Esta proposta já foi contratada.");
            }

            var contratacao = new Contratacao(request.PropostaId);
            await _repository.AddAsync(contratacao);

            return new ContratacaoResponse(contratacao.Id, contratacao.PropostaId, contratacao.DataContratacao);
        }
    }
}
