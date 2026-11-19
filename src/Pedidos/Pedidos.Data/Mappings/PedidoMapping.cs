using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pedidos.Domain.Models;
using Pedidos.Domain.ValueObjects;

namespace Pedidos.Data.Mappings
{
    public class PedidoMapping : IEntityTypeConfiguration<Pedido>
    {
        public void Configure(EntityTypeBuilder<Pedido> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.CompradorId).
                IsRequired();

            builder.Property(p => p.ValorTotal).
                IsRequired();

            builder.Property(p => p.DataCriacao).
                IsRequired();

            builder.OwnsMany<PedidoItem>( "Itens", itens =>
            {
                itens.HasKey("Id");
                itens.Property(i => i.ProdutoId).IsRequired();
                itens.Property(i => i.Quantidade).IsRequired();
                itens.Property(i => i.ValorUnitario).IsRequired();

            });
            builder.Navigation("Itens")
               .HasField("_itens")
               .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
