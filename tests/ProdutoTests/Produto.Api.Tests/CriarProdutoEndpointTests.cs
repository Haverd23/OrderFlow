using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Produtos.Api.Request;
using Produtos.Application.Services.Requests;
using Produtos.Data;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace Produto.Api.Tests
{
    public class CriarProdutoEndpointTests
    : IClassFixture<SqlServerFixture>, IAsyncLifetime
    {
        private readonly SqlServerFixture _sqlServerFixture;

        private ProdutosApiFactory _factory = null!;
        private HttpClient _client = null!;

        public CriarProdutoEndpointTests(SqlServerFixture sqlServerFixture)
        {
            _sqlServerFixture = sqlServerFixture;
        }

        public async Task InitializeAsync()
        {
            _factory = new ProdutosApiFactory(
                _sqlServerFixture.ConnectionString
            );

            await _factory.InitializeDatabaseAsync();

            _client = _factory.CreateClient();
        }

        public async Task DisposeAsync()
        {
            _client.Dispose();
            await _factory.DisposeAsync();
        }

        [Fact]
        public async Task CriarProduto_DeveRetornarCreated()
        {
            // Arrange
            var request = new CriarProdutoRequest
            {
                Nome = "Notebook",
                Descricao = "Notebook Dell",
                Valor = 3500,
                Quantidade = 10
            };

            // Act
            var response = await _client.PostAsJsonAsync(
                "/Produto",
                request
            );

            // Assert - Status HTTP
            response.StatusCode.Should().Be(HttpStatusCode.Created);

            // Assert - Persistência no banco
            using var scope = _factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ProdutoDbContext>();

            var produto = await context.Produtos
                .FirstOrDefaultAsync(p => p.Nome == request.Nome);

            produto.Should().NotBeNull();
            produto!.Descricao.Should().Be(request.Descricao);
            produto.Valor.Should().Be(request.Valor);
            produto.Quantidade.Should().Be(request.Quantidade);

            _factory.EstoqueServiceMock.Verify(
           x => x.CriarEstoque(It.Is<CriarEstoqueRequest>(e =>
               e.Quantidade == request.Quantidade)),
           Times.Once);
        }
    }
}