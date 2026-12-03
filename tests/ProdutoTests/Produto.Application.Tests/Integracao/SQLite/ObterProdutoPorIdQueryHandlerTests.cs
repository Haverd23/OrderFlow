using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Produtos.Application.Queries.ObterProdutoPorId;
using Produtos.Data;
using Produtos.Data.Repository;
using ProdutoEntity = Produtos.Domain.Models.Produto;

namespace Produto.Application.Tests.Integracao.SQLite
{
    public class ObterProdutoPorIdQueryHandlerTests 
    {
        private readonly SqliteConnection _connection;
        private readonly ProdutoDbContext _context;
        private readonly ProdutoRepository _repository;
        private readonly ObterProdutoPorIdQueryHandler _handler;

        public ObterProdutoPorIdQueryHandlerTests()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<ProdutoDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new ProdutoDbContext(options);
            _context.Database.EnsureCreated();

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

     
    }
}
