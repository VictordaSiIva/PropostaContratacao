using System;
using System.Threading.Tasks;
using Moq;
using Xunit;
using FluentAssertions;
using ContratacaoService.Core.Application;
using ContratacaoService.Core.Domain;

namespace ContratacaoService.Tests
{
    public class ContratacaoAppServiceTests
    {
        private readonly Mock<IContratacaoRepository> _repositoryMock;
        private readonly Mock<IPropostaServiceClient> _propostaClientMock;
        private readonly ContratacaoAppService _sut;

        public ContratacaoAppServiceTests()
        {
            _repositoryMock = new Mock<IContratacaoRepository>();
            _propostaClientMock = new Mock<IPropostaServiceClient>();
            _sut = new ContratacaoAppService(_repositoryMock.Object, _propostaClientMock.Object);
        }

        [Fact]
        public async Task ContratarAsync_DeveCriarContratacao_QuandoPropostaAprovada()
        {
            // Arrange
            var propostaId = Guid.NewGuid();
            var request = new ContratarRequest(propostaId);
            _propostaClientMock.Setup(c => c.IsPropostaAprovadaAsync(propostaId)).ReturnsAsync(true);
            _repositoryMock.Setup(r => r.GetByPropostaIdAsync(propostaId)).ReturnsAsync((Contratacao)null);

            // Act
            var result = await _sut.ContratarAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.PropostaId.Should().Be(propostaId);
            _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Contratacao>()), Times.Once);
        }

        [Fact]
        public async Task ContratarAsync_DeveLancarExcecao_QuandoPropostaNaoAprovada()
        {
            // Arrange
            var propostaId = Guid.NewGuid();
            var request = new ContratarRequest(propostaId);
            _propostaClientMock.Setup(c => c.IsPropostaAprovadaAsync(propostaId)).ReturnsAsync(false);

            // Act
            Func<Task> act = async () => await _sut.ContratarAsync(request);

            // Assert
            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("A proposta deve estar Aprovada para ser contratada.");
        }
    }
}
