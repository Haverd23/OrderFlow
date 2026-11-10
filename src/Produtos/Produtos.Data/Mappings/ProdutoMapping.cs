using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Produtos.Domain.Models;
namespace Produtos.Data.Mappings
{
    public class ProdutoMapping : IEntityTypeConfiguration<Produto>
    {
        public void Configure(EntityTypeBuilder<Produto> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Nome).
                IsRequired().
                HasMaxLength(80);

            builder.Property(p => p.Descricao).
                IsRequired().
                HasMaxLength(500);

            builder.Property(p => p.Quantidade).
                IsRequired();

            builder.Property(p => p.Valor)
                .IsRequired();
                
                

                
        }
    }
}
