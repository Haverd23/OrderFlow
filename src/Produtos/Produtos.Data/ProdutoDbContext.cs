using Microsoft.EntityFrameworkCore;
using Order.Core.Data;
using Produtos.Domain.Models;

namespace Produtos.Data
{
    public class ProdutoDbContext : DbContext, IUnityOfWork
    {
        public ProdutoDbContext(DbContextOptions options): base(options) { }

        public DbSet<Produto> Produtos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach (var property in modelBuilder.Model.GetEntityTypes().SelectMany(
                e => e.GetProperties().Where(p => p.ClrType == typeof(string))))
                property.SetColumnType("varchar(100)");
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProdutoDbContext).Assembly);
        }

        public async Task<bool> Commit()
        {
            try
            {
                var result = await base.SaveChangesAsync();
                return result > 0;
            }
            catch(Exception ex)
            {
                throw new Exception("Erro ao salvar as mudanças no banco de dados");

            }
        }
    }
}
