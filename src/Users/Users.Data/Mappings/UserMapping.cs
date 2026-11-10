using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Users.Domain.Models;
namespace Users.Data.Mappings
{
    public class UserMapping : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Nome).
                IsRequired();

            builder.OwnsOne(e => e.Email, email =>
            {
                email.Property(e => e.Mail).IsRequired();
            });

            builder.Property(u => u.Senha).
                IsRequired();

            builder.OwnsOne(e => e.Endereco, endereco =>
            {
                endereco.Property(e => e.CEP).IsRequired();
                endereco.Property(e => e.Numero).IsRequired();
                endereco.Property(e => e.Logradouro).IsRequired();
                endereco.Property(e => e.Bairro).IsRequired();
                endereco.Property(e => e.Cidade).IsRequired();
                endereco.Property(e => e.Estado).IsRequired();

            });

            builder.Property(u => u.Role).HasConversion<int>().IsRequired();
        }
    }
}
