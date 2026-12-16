using Cadastro.Domain.PessoaAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cadastro.Infra.Data.Configurations;

internal sealed class PessoaEntityTypeConfiguration : IEntityTypeConfiguration<Pessoa>
{
    public void Configure(EntityTypeBuilder<Pessoa> builder)
    {
        builder.ToTable("Pessoa", "dbo");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).UseIdentityColumn();

        builder.Property(p => p.Nome)
            .IsRequired()
            .HasMaxLength(Pessoa.NomeMaxLength);

        builder.Property(p => p.Cpf)
            .HasColumnName("CPF")
            .IsRequired()
            .HasMaxLength(CpfValidator.Length);

        builder.Property(p => p.CidadeId)
            .HasColumnName("Id_Cidade");

        builder.HasOne(p => p.Cidade)
            .WithMany(c => c.Pessoas)
            .HasForeignKey(p => p.CidadeId)
            .IsRequired();
    }
}
