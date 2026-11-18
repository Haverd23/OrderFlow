using Estoque.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System;
using System.Collections.Generic;
using System.Text;

namespace Estoque.Api.Tests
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
                .GetRequiredService<EstoqueDbContext>();

            await context.Database.EnsureCreatedAsync();
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<EstoqueDbContext>>();
                services.RemoveAll<EstoqueDbContext>();

                services.AddDbContext<EstoqueDbContext>(options =>
                    options.UseSqlServer(_connectionString));
            });
        }
    }
}
