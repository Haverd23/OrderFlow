using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Order.Core.Web.ApiResponse;
using Produtos.Application.DTOs;
using Produtos.Application.Queries.ObterProdutoPorId;
using Produtos.Data;
using Produtos.Data.Repository;
using System.Net;
using System.Net.Http.Json;
using ProdutoEntity = Produtos.Domain.Models.Produto;

namespace Produto.Api.Tests
{
    public class ObterProdutoPorIdEndpointTests
    : IClassFixture<SqlServerFixture>, IAsyncLifetime
    {
        private readonly SqlServerFixture _sqlServerFixture;

        private ProdutosApiFactory _factory = null!;
        private HttpClient _client = null!;

        public ObterProdutoPorIdEndpointTests(
            SqlServerFixture sqlServerFixture)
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

        [Fact]
        public async Task ObterProdutoPorId_DeveRetornarProduto()
        {
            // Arrange
            using var scope = _factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ProdutoDbContext>();

            var produto = new ProdutoEntity(
                "Notebook",
                "Notebook Dell",
                3500
            );

            context.Produtos.Add(produto);
            await context.SaveChangesAsync();

            // Act
            var response = await _client.GetAsync(
                $"/Produto/{produto.Id}"
            );

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content
                 .ReadFromJsonAsync<ApiResponse<ProdutoResponse>>();

            result.Should().NotBeNull();
            result.Dados!.Nome.Should().Be("Notebook");
            result.Dados.Descricao.Should().Be("Notebook Dell");
            result.Dados.Valor.Should().Be(3500);
        }

        public async Task DisposeAsync()
        {
            _client.Dispose();
            await _factory.DisposeAsync();
        }
    }
}