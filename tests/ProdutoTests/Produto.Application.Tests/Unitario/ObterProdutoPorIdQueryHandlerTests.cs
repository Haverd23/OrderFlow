using FluentAssertions;
using Moq;
using Produtos.Application.Queries.ObterProdutoPorId;
using Produtos.Domain.Repository;
using ProdutoEntity = Produtos.Domain.Models.Produto;
namespace Produto.Application.Tests.Unitario
{
    public class ObterProdutoPorIdQueryHandlerTests
    {
        private readonly Mock<IProdutoRepository> _repositoryMock;
        private readonly ObterProdutoPorIdQueryHandler _handler;

        public ObterProdutoPorIdQueryHandlerTests()
        {
            _repositoryMock = new Mock<IProdutoRepository>();
            _handler = new ObterProdutoPorIdQueryHandler(
               _repositoryMock.Object);
        }

        [Fact]
        public async Task HandleAsync_DeveRetornarProduto()
        {
            // Arrange
            var produto = new ProdutoEntity(
                "Notebook",
                "Notebook Dell",
                3500,
                10
            );

            _repositoryMock
                .Setup(x => x.ObterProdutoPorId(produto.Id))
                .ReturnsAsync(produto);

            var query = new ObterProdutoPorIdQuery(produto.Id);

            // Act
            var result = await _handler.HandleAsync(query);

            // Assert
            result.Should().NotBeNull();
            result.Nome.Should().Be("Notebook");
            result.Descricao.Should().Be("Notebook Dell");
            result.Valor.Should().Be(3500);
        }
    }
}
