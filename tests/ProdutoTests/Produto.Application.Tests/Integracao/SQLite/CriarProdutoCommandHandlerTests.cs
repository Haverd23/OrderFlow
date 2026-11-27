using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Order.Core.DomainObjects;
using Produtos.Application.Commands.CriarProduto;
using Produtos.Application.Services;
using Produtos.Data;
using Produtos.Data.Repository;
namespace Produto.Application.Tests.Integracao.SQLite
{
    public class CriarProdutoCommandHandlerTests
    {
        private readonly SqliteConnection _connection;
        private readonly ProdutoDbContext _context;
        private readonly ProdutoRepository _repository;
        private readonly EstoqueService _estoqueService;
        private readonly CriarProdutoCommandHandler _handler;

        public CriarProdutoCommandHandlerTests()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<ProdutoDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new ProdutoDbContext(options);

            _context.Database.EnsureCreated();

            _repository = new ProdutoRepository(_context);

            var httpHandler = new FakeHttpMessageHandler();

            var httpClient = new HttpClient(httpHandler)
            {
                BaseAddress = new Uri("http://localhost")
            };

            _estoqueService = new EstoqueService(httpClient);

            _handler = new CriarProdutoCommandHandler(
                _repository,
                _estoqueService
            );
        }

        [Fact]
        public async Task CriarProduto_DevePersistirProdutoNoBanco()
        {
            // Arrange
            var command = new CriarProdutoCommand(
                "Notebook",
                "Notebook Dell",
                3500,
                10
            );

            // Act
            var produtoId = await _handler.HandleAsync(command);

            // Assert
            var produto = await _context.Produtos.FindAsync(produtoId);

            produto.Should().NotBeNull();
            produto!.Nome.Should().Be("Notebook");
            produto.Id.Should().Be(produtoId);
        }

        [Fact]
        public async Task CriarProduto_QuandoNomeForNulo_DeveLancarExcecao()
        {
            // Arrange
            var command = new CriarProdutoCommand(
                null,
                "Notebook Dell",
                3500,
                10
            );

            // Act
            var act = async () => await _handler.HandleAsync(command);

            // Assert
            await act.Should()
                .ThrowAsync<DomainException>();
        }
    }
}