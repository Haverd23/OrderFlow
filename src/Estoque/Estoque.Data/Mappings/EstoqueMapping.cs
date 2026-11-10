using EstoqueModel = Estoque.Domain.Models.Estoque;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Estoque.Data.Mappings
{
    public class EstoqueMapping : IEntityTypeConfiguration<EstoqueModel>
    {
        public void Configure(EntityTypeBuilder<EstoqueModel> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.ProdutoId).
                IsRequired();

            builder.Property(e => e.Quantidade).
                IsRequired();
        }
    }
}
