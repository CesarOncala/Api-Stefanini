using Cadastro.Domain.CidadeAggregate;
using Cadastro.Domain.Common;
using Cadastro.Domain.PessoaAggregate;
using Microsoft.EntityFrameworkCore;

namespace Cadastro.Infra.Data;

public sealed class CadastroContext(DbContextOptions<CadastroContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Pessoa> Pessoas => Set<Pessoa>();

    public DbSet<Cidade> Cidades => Set<Cidade>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CadastroContext).Assembly);
    }
}
