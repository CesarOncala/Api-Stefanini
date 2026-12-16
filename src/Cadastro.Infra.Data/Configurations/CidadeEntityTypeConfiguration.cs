using Cadastro.Domain.CidadeAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cadastro.Infra.Data.Configurations;

internal sealed class CidadeEntityTypeConfiguration : IEntityTypeConfiguration<Cidade>
{
    public void Configure(EntityTypeBuilder<Cidade> builder)
    {
        builder.ToTable("Cidade", "dbo");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).UseIdentityColumn();

        builder.Property(c => c.Nome)
            .IsRequired()
            .HasMaxLength(Cidade.NomeMaxLength);

        builder.Property(c => c.Uf)
            .HasColumnName("UF")
            .IsRequired()
            .HasMaxLength(2);

        builder.Navigation(c => c.Pessoas)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
