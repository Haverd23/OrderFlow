using Moq;
using Order.Core.Data;
using Order.Core.DomainObjects;
using Produtos.Application.Commands.CriarProduto;
using Produtos.Domain.Repository;
using ProdutoEntity = Produtos.Domain.Models.Produto;


namespace Produto.Application.Tests.Unitario
{
    public class CriarProdutoCommandHandlerTests
    {
        private readonly Mock<IProdutoRepository> _repositoryMock;
        private readonly Mock<IUnityOfWork> _unitOfWorkMock;
        private readonly CriarProdutoCommandHandler _handler;

        public CriarProdutoCommandHandlerTests()
        {
            _repositoryMock = new Mock<IProdutoRepository>();
            _unitOfWorkMock = new Mock<IUnityOfWork>();

            _repositoryMock
                .SetupGet(r => r.UnityOfWork)
                .Returns(_unitOfWorkMock.Object);

            _handler = new CriarProdutoCommandHandler(
                _repositoryMock.Object
            );
        }

        [Fact]
        public async Task HandleAsync_DeveCriarProdutoComSucesso()
        {
            // Arrange
                var command = new CriarProdutoCommand(
                    "Teclado",
                    "Teclado mecânico",
                    250,
                    10
                    );

            _repositoryMock
                .Setup(r => r.CriarProduto(It.IsAny<ProdutoEntity>()))
                .Returns(Task.CompletedTask);

            _unitOfWorkMock
                .Setup(u => u.Commit())
                .ReturnsAsync(true);

            // Act
            var resultado = await _handler.HandleAsync(command);

            // Assert
            Assert.NotEqual(Guid.Empty, resultado);

            _repositoryMock.Verify(
                r => r.CriarProduto(It.Is<ProdutoEntity>(p =>
                    p.Nome == command.Nome &&
                    p.Descricao == command.Descricao &&
                    p.Valor == command.Valor &&
                    p.Quantidade == command.Quantidade
                )),
                Times.Once
            );

            _unitOfWorkMock.Verify(
                u => u.Commit(),
                Times.Once
            );
        }
        [Fact]
        public async Task HandleAsync_DeveLancarExcecao_QuandoCommitFalhar()
        {
            // Arrange
            var command = new CriarProdutoCommand(
                "Teclado",
                "Teclado mecânico",
                250,
                10
            );

            _repositoryMock
                .Setup(r => r.CriarProduto(It.IsAny<ProdutoEntity>()))
                .Returns(Task.CompletedTask);

            _unitOfWorkMock
                .Setup(u => u.Commit())
                .ReturnsAsync(false);

            // Act
            var exception = await Assert.ThrowsAsync<DomainException>(
                () => _handler.HandleAsync(command)
            );

            // Assert
            Assert.Equal("Erro ao criar Produto", exception.Message);
        }
    }
}
