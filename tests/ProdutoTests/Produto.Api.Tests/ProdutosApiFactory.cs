using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Produtos.Data;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.DependencyInjection;


namespace Produto.Api.Tests
{
    public class ProdutosApiFactory : WebApplicationFactory<Program>
    {
        private readonly string _connectionString;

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
            });
        }
    }
}
