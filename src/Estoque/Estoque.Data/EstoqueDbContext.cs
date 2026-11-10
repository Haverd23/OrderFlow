using Microsoft.EntityFrameworkCore;
using Order.Core.Data;
using EstoqueModel = Estoque.Domain.Models.Estoque;

namespace Estoque.Data
{
    public class EstoqueDbContext : DbContext, IUnityOfWork
    {
        public EstoqueDbContext(DbContextOptions options): base(options) { }

        public DbSet<EstoqueModel> Estoque { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach (var property in modelBuilder.Model.GetEntityTypes().SelectMany(
                e => e.GetProperties().Where(p => p.ClrType == typeof(string))))
                property.SetColumnType("varchar(100)");
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(EstoqueDbContext).Assembly);
        }
        public async Task<bool> Commit()
        {
            try
            {
                var result = await base.SaveChangesAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao salvar as mudanças no banco de dados");

            }
        }
    }
}
