using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Cadastro.Infra.Data;

/// <summary>
/// Used only by the <c>dotnet ef</c> tooling, so migrations can be created without
/// booting the API or reaching a real database.
/// </summary>
internal sealed class DesignTimeCadastroContextFactory : IDesignTimeDbContextFactory<CadastroContext>
{
    public CadastroContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<CadastroContext>()
            .UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=Cadastro;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        return new CadastroContext(options);
    }
}
