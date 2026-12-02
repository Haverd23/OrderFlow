using Estoque.Application.Commands.RemoverDeEstoque;
using Estoque.Domain.Repository;
using FluentAssertions;
using Moq;
using Order.Core.Data;
using EstoqueEntity = Estoque.Domain.Models.Estoque;

namespace Estoque.Application.Tests.Unitario
{

    public class RemoverDeEstoqueCommandHandlerTests
    {
        private readonly Mock<IEstoqueRepository> _repositoryMock;
        private readonly Mock<IUnityOfWork> _unityOfWorkMock;
        private readonly RemoverDeEstoqueCommandHandler _handler;

        public RemoverDeEstoqueCommandHandlerTests()
        {
            _repositoryMock = new Mock<IEstoqueRepository>();
            _unityOfWorkMock = new Mock<IUnityOfWork>();

            _repositoryMock
                .SetupGet(r => r.UnityOfWork)
                .Returns(_unityOfWorkMock.Object);

            _handler = new RemoverDeEstoqueCommandHandler(
                _repositoryMock.Object);
        }

        [Fact]
        public async Task HandleAsync_DeveRemoverDeEstoqueComSucesso()
        {
            // Arrange
            var produtoId = Guid.NewGuid();

            var command = new RemoverDeEstoqueCommand(
                produtoId, 5);

            var produtoEstoque = new EstoqueEntity(
                produtoId, 10);

            _repositoryMock
                .Setup(r => r.ObterProdutoPorId(produtoId))
                .ReturnsAsync(produtoEstoque);

            _unityOfWorkMock
                .Setup(u => u.Commit())
                .ReturnsAsync(true);

            // Act
            var resultado = await _handler.HandleAsync(command);

            // Assert
            resultado.Should().Be(produtoId);

            produtoEstoque.Quantidade.Should().Be(5);

            _repositoryMock.Verify(
                r => r.ObterProdutoPorId(produtoId),
                Times.Once);

            _unityOfWorkMock.Verify(
                u => u.Commit(),
                Times.Once);
        }
    }
}