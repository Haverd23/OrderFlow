using Microsoft.EntityFrameworkCore;
using Order.Core.Data;
using Pedidos.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pedidos.Data
{
    public class PedidoDbContext : DbContext, IUnityOfWork
    {
        public PedidoDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Pedido> Pedidos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach (var property in modelBuilder.Model.GetEntityTypes().SelectMany(
                e => e.GetProperties().Where(p => p.ClrType == typeof(string))))
                property.SetColumnType("varchar(100)");
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PedidoDbContext).Assembly);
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
