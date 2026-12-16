using Cadastro.Domain.CidadeAggregate;
using Microsoft.EntityFrameworkCore;

namespace Cadastro.Infra.Data.Repositories;

internal sealed class CidadeRepository(CadastroContext context) : ICidadeRepository
{
    public async Task<IReadOnlyList<Cidade>> ListAsync(CancellationToken cancellationToken = default) =>
        await context.Cidades
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync(cancellationToken);

    public Task<Cidade?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        context.Cidades.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public Task<Cidade?> GetByIdWithPessoasAsync(int id, CancellationToken cancellationToken = default) =>
        context.Cidades
            .Include(c => c.Pessoas)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public void Add(Cidade cidade) => context.Cidades.Add(cidade);

    public void Remove(Cidade cidade) => context.Cidades.Remove(cidade);
}
