using Estoque.Application.Commands.CriarEstoque;
using EstoqueEntity = Estoque.Domain.Models.Estoque;
using Estoque.Domain.Repository;
using EstoqueApplication.Commands.CriarEstoque;
using Moq;
using Order.Core.Data;
using Order.Core.DomainObjects;
using FluentAssertions;

namespace Estoque.Application.Tests.Unitario
{
    public class CriarEstoqueCommandHandlerTests
    {
        private readonly Mock<IEstoqueRepository> _repositoryMock;
        private readonly Mock<IUnityOfWork> _unityOfWorkMock;
        private readonly CriarEstoqueCommandHandler _handler;

        public CriarEstoqueCommandHandlerTests()
        {
            _repositoryMock = new Mock<IEstoqueRepository>();
            _unityOfWorkMock = new Mock<IUnityOfWork>();

            _repositoryMock
                .SetupGet(r => r.UnityOfWork)
                .Returns(_unityOfWorkMock.Object);

            _handler = new CriarEstoqueCommandHandler(
               _repositoryMock.Object
           );
        }
        [Fact]
        public async Task HandleAsync_DeveCriarEstoqueComSucesso()
        {
            // Arrange
            var command = new CriarEstoqueCommand(
                Guid.NewGuid(),
                5
                );

            _repositoryMock
                .Setup(r => r.CriarEstoque(It.IsAny<EstoqueEntity>()))
                .Returns(Task.CompletedTask);

            _unityOfWorkMock
                .Setup(u => u.Commit())
                .ReturnsAsync(true);

            // Act
            var resultado = await _handler.HandleAsync(command);

            // Assert
            resultado.Should().NotBeEmpty();
            _repositoryMock.Verify(
                r => r.CriarEstoque(It.Is<EstoqueEntity>(e =>
                    e.ProdutoId == command.ProdutoId &&
                    e.Quantidade == command.Quantidade

                )),
                Times.Once
            );

            _unityOfWorkMock.Verify(
                u => u.Commit(),
                Times.Once
            );
        }
        [Fact]
        public async Task HandleAsync_DeveLancarExcecao_QuandoCommitFalhar()
        {
            // Arrange
            var command = new CriarEstoqueCommand(
                Guid.NewGuid(),
                5
            );

            _repositoryMock
                .Setup(r => r.CriarEstoque(It.IsAny<EstoqueEntity>()))
                .Returns(Task.CompletedTask);

            _unityOfWorkMock
                .Setup(u => u.Commit())
                .ReturnsAsync(false);

            // Act
            var act = () => _handler.HandleAsync(command);

            // Assert
            await act.Should()
                .ThrowAsync<DomainException>()
                .WithMessage("Erro ao criar Estoque");
        }
    }
}
