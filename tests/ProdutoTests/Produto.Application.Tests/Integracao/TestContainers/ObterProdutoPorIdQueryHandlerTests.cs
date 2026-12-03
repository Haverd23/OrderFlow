using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Produtos.Application.Queries.ObterProdutoPorId;
using Produtos.Data;
using Produtos.Data.Repository;
using ProdutoEntity = Produtos.Domain.Models.Produto;

namespace Produto.Application.Tests.Integracao.TestContainers
{
    public class ObterProdutoPorIdQueryHandlerTests
    : IClassFixture<SqlServerFixture>, IAsyncLifetime
    {
        private readonly SqlServerFixture _fixture;

        private ProdutoDbContext _context = null!;
        private ProdutoRepository _repository = null!;
        private ObterProdutoPorIdQueryHandler _handler = null!;

        public ObterProdutoPorIdQueryHandlerTests(SqlServerFixture fixture)
        {
            _fixture = fixture;
        }

        public async Task InitializeAsync()
        {
            var options = new DbContextOptionsBuilder<ProdutoDbContext>()
                .UseSqlServer(_fixture.ConnectionString)
                .Options;

            _context = new ProdutoDbContext(options);

            await _context.Database.EnsureCreatedAsync();

            _repository = new ProdutoRepository(_context);

            _handler = new ObterProdutoPorIdQueryHandler(_repository);
        }

        [Fact]
        public async Task HandleAsync_DeveRetornarProduto()
        {
            // Arrange
            var produto = new ProdutoEntity(
                "Notebook",
                "Notebook Dell",
                3500,
                5
            );

            await _repository.CriarProduto(produto);
            await _repository.UnityOfWork.Commit();

            var query = new ObterProdutoPorIdQuery(produto.Id);

            // Act
            var result = await _handler.HandleAsync(query);

            // Assert
            result.Should().NotBeNull();
            result.Nome.Should().Be("Notebook");
            result.Descricao.Should().Be("Notebook Dell");
            result.Valor.Should().Be(3500);
        }

        public async Task DisposeAsync()
        {
            if (_context != null)
                await _context.DisposeAsync();
        }
    }
}