using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using Xunit;
using FluentAssertions;
using PropostaService.Core.Application;
using PropostaService.Core.Domain;

namespace PropostaService.Tests
{
    public class PropostaAppServiceTests
    {
        private readonly Mock<IPropostaRepository> _repositoryMock;
        private readonly PropostaAppService _sut;

        public PropostaAppServiceTests()
        {
            _repositoryMock = new Mock<IPropostaRepository>();
            _sut = new PropostaAppService(_repositoryMock.Object);
        }

        [Fact]
        public async Task CriarAsync_DeveSalvarPropostaERetornarResponse()
        {
            // Arrange
            var request = new CriarPropostaRequest("João Silva", 1500.50m);

            // Act
            var result = await _sut.CriarAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.NomeSegurado.Should().Be(request.NomeSegurado);
            result.ValorPremio.Should().Be(request.ValorPremio);
            result.Status.Should().Be("EmAnalise");
            _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Proposta>()), Times.Once);
        }

        [Fact]
        public async Task AprovarAsync_DeveMudarStatusParaAprovada()
        {
            // Arrange
            var proposta = new Proposta("João Silva", 1000m);
            _repositoryMock.Setup(r => r.GetByIdAsync(proposta.Id)).ReturnsAsync(proposta);

            // Act
            await _sut.AprovarAsync(proposta.Id);

            // Assert
            proposta.Status.Should().Be(StatusProposta.Aprovada);
            _repositoryMock.Verify(r => r.UpdateAsync(proposta), Times.Once);
        }

        [Fact]
        public async Task AprovarAsync_DeveLancarExcecao_QuandoPropostaNaoExiste()
        {
            // Arrange
            var id = Guid.NewGuid();
            _repositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Proposta)null);

            // Act
            Func<Task> act = async () => await _sut.AprovarAsync(id);

            // Assert
            await act.Should().ThrowAsync<KeyNotFoundException>();
        }
    }
}
