using System.Net;
using Cadastro.Application.Cidades;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;

namespace Cadastro.Api.IntegrationTests;

public sealed class InfrastructureEndpointsTests(CadastroApiFactory factory) : IClassFixture<CadastroApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Health_reports_healthy_when_the_database_is_reachable()
    {
        var response = await factory.CreateClient().GetAsync("/health", Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync(Ct)).ShouldBe("Healthy");
    }

    [Fact]
    public async Task Unexpected_errors_return_500_problem_details_without_leaking_the_exception()
    {
        var failingService = Substitute.For<ICidadeService>();
        failingService.GetAllAsync(Arg.Any<CancellationToken>())
            .Returns<Task<IReadOnlyList<CidadeResponse>>>(_ => throw new InvalidOperationException("connection string with secrets"));

        var client = factory
            .WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
                services.Replace(ServiceDescriptor.Scoped<ICidadeService>(_ => failingService))))
            .CreateClient();

        var response = await client.GetAsync("/api/Cidade", Ct);

        var problem = await response.ShouldBeProblemAsync(HttpStatusCode.InternalServerError);
        problem.Detail.ShouldBeNull();
        (await response.Content.ReadAsStringAsync(Ct)).ShouldNotContain("secrets");
    }

    [Fact]
    public async Task Unknown_routes_return_404_problem_details()
    {
        var response = await factory.CreateClient().GetAsync("/api/Cidade/not-a-number", Ct);

        await response.ShouldBeProblemAsync(HttpStatusCode.NotFound);
    }
}
