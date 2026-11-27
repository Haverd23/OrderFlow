using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using Produtos.Application.Services.Interfaces;
using Produtos.Application.Services.Requests;
using Produtos.Data;


namespace Produto.Api.Tests
{
    public class ProdutosApiFactory : WebApplicationFactory<Program>
    {
        private readonly string _connectionString;

        public Mock<IEstoqueService> EstoqueServiceMock { get; } = new();

        public ProdutosApiFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task InitializeDatabaseAsync()
        {
            using var scope = Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ProdutoDbContext>();

            await context.Database.EnsureCreatedAsync();
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<ProdutoDbContext>>();
                services.RemoveAll<ProdutoDbContext>();

                services.AddDbContext<ProdutoDbContext>(options =>
                    options.UseSqlServer(_connectionString));

                services.RemoveAll<IEstoqueService>();

                EstoqueServiceMock
                    .Setup(x => x.CriarEstoque(It.IsAny<CriarEstoqueRequest>()))
                    .Returns(Task.CompletedTask);

                services.AddScoped<IEstoqueService>(
                    _ => EstoqueServiceMock.Object);
            });
        }
    }
}