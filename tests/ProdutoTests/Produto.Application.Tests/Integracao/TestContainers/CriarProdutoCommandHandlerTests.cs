using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Produtos.Application.Commands.CriarProduto;
using Produtos.Application.Services;
using Produtos.Data;
using Produtos.Data.Repository;

namespace Produto.Application.Tests.Integracao.TestContainers
{
    public class CriarProdutoCommandHandlerTests
    : IClassFixture<SqlServerFixture>, IAsyncLifetime
    {
        private readonly SqlServerFixture _fixture;

        private ProdutoDbContext _context = null!;
        private ProdutoRepository _repository = null!;
        private EstoqueService _estoqueService = null!;
        private CriarProdutoCommandHandler _handler = null!;
        private HttpClient _httpClient = null!;

        public CriarProdutoCommandHandlerTests(SqlServerFixture fixture)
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

            var fakeHttpHandler = new FakeHttpMessageHandler();

            _httpClient = new HttpClient(fakeHttpHandler)
            {
                BaseAddress = new Uri("http://localhost")
            };

            _estoqueService = new EstoqueService(_httpClient);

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
            var produto = await _context.Produtos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == produtoId);

            produto.Should().NotBeNull();

            produto!.Id.Should().Be(produtoId);
            produto.Nome.Should().Be("Notebook");
            produto.Descricao.Should().Be("Notebook Dell");
            produto.Valor.Should().Be(3500);
            produto.Quantidade.Should().Be(10);
        }

        public async Task DisposeAsync()
        {
            _httpClient?.Dispose();

            if (_context != null)
                await _context.DisposeAsync();
        }
    }
}