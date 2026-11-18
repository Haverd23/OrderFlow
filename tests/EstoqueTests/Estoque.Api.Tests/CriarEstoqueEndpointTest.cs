using Estoque.Api.Requests;
using Estoque.Data;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace Estoque.Api.Tests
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
            var request = new CriarEstoqueRequest
            {
                ProdutoId = Guid.NewGuid(),
                Quantidade = 5
            };

            // Act
            var response = await _client.PostAsJsonAsync(
                "/Estoque",
                request
            );

            // Assert - Status HTTP
            response.StatusCode.Should().Be(HttpStatusCode.Created);

            // Assert - Persistência no banco
            using var scope = _factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<EstoqueDbContext>();

            var produto = await context.Estoque
                .FirstOrDefaultAsync(p => p.ProdutoId == request.ProdutoId);

            produto.Should().NotBeNull();
            produto.Quantidade.Should().Be(request.Quantidade);
        }
    }
}