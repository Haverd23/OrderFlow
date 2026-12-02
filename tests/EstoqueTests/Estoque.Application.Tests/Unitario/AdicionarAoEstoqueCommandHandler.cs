
using Estoque.Application.Commands.AdicionarAoEstoque;
using Estoque.Domain.Repository;
using FluentAssertions;
using Moq;
using Order.Core.Data;
using EstoqueEntity = Estoque.Domain.Models.Estoque;

namespace Estoque.Application.Tests.Unitario
{
    public class AdicionarAoEstoqueCommandHandlerTests
    {
        private readonly Mock<IEstoqueRepository> _repositoryMock;
        private readonly Mock<IUnityOfWork> _unityOfWorkMock;
        private readonly AdicionarAoEstoqueCommandHandler _handler;

        public AdicionarAoEstoqueCommandHandlerTests()
        {
            _repositoryMock = new Mock<IEstoqueRepository>();
            _unityOfWorkMock = new Mock<IUnityOfWork>();

            _repositoryMock
                .SetupGet(r => r.UnityOfWork)
                .Returns(_unityOfWorkMock.Object);

            _handler = new AdicionarAoEstoqueCommandHandler(
               _repositoryMock.Object
           );
        }
        [Fact]
        public async Task HandleAsync_DeveIncrementarEstoque()
        {
            // Arrange
            var produtoId = Guid.NewGuid();
            var estoque = new EstoqueEntity(produtoId, 5);
            var command = new AdicionarAoEstoqueCommand(
                produtoId,
                5
                );

            _repositoryMock
                 .Setup(r => r.ObterProdutoPorId(produtoId))
                 .ReturnsAsync(estoque);

            _unityOfWorkMock
                .Setup(u => u.Commit())
                .ReturnsAsync(true);



            // Act
            var resultado = await _handler.HandleAsync(command);

            // Assert
            estoque.Quantidade.Should().Be(10);
            resultado.Should().NotBeEmpty();
            _unityOfWorkMock.Verify(
                u => u.Commit(),
                Times.Once
            );
        }
    }
}
