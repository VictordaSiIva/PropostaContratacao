using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using ContratacaoService.Core.Domain;

namespace ContratacaoService.Api.Infrastructure
{
    public class PropostaServiceClient : IPropostaServiceClient
    {
        private readonly HttpClient _httpClient;

        public PropostaServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> IsPropostaAprovadaAsync(Guid propostaId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/propostas/{propostaId}");
                if (!response.IsSuccessStatusCode) return false;

                var proposta = await response.Content.ReadFromJsonAsync<PropostaDto>();
                return proposta?.Status == "Aprovada";
            }
            catch
            {
                return false;
            }
        }

        private record PropostaDto(Guid Id, string Status);
    }
}
