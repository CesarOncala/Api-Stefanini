using Cadastro.Domain.PessoaAggregate;
using Microsoft.EntityFrameworkCore;

namespace Cadastro.Infra.Data.Repositories;

internal sealed class PessoaRepository(CadastroContext context) : IPessoaRepository
{
    public async Task<IReadOnlyList<Pessoa>> ListAsync(CancellationToken cancellationToken = default) =>
        await context.Pessoas
            .AsNoTracking()
            .Include(p => p.Cidade)
            .OrderBy(p => p.Id)
            .ToListAsync(cancellationToken);

    public Task<Pessoa?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        context.Pessoas
            .Include(p => p.Cidade)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public void Add(Pessoa pessoa) => context.Pessoas.Add(pessoa);

    public void Remove(Pessoa pessoa) => context.Pessoas.Remove(pessoa);
}
