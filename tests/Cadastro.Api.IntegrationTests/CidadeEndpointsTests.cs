using System.Net;
using System.Net.Http.Json;
using Cadastro.Application.Cidades;
using Cadastro.Application.Pessoas;

namespace Cadastro.Api.IntegrationTests;

public sealed class CidadeEndpointsTests(CadastroApiFactory factory) : IClassFixture<CadastroApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Post_returns_201_with_the_location_of_the_new_city()
    {
        var response = await _client.PostAsJsonAsync("/api/Cidade", new CreateCidadeRequest("Campinas", "sp"), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<CidadeResponse>(Ct);
        created.ShouldNotBeNull();
        created.Uf.ShouldBe("SP");
        response.Headers.Location.ShouldNotBeNull();
        response.Headers.Location.AbsolutePath.ShouldBe($"/api/Cidade/{created.Id}");

        var fetched = await _client.GetFromJsonAsync<CidadeDetailsResponse>(response.Headers.Location, Ct);
        fetched.ShouldNotBeNull();
        fetched.Nome.ShouldBe("Campinas");
        fetched.Pessoas.ShouldBeEmpty();
    }

    [Fact]
    public async Task Post_with_an_invalid_uf_returns_400_problem_details()
    {
        var response = await _client.PostAsJsonAsync("/api/Cidade", new CreateCidadeRequest("Campinas", "XX"), Ct);

        var problem = await response.ShouldBeProblemAsync(HttpStatusCode.BadRequest);
        problem.Detail.ShouldNotBeNull();
        problem.Detail.ShouldStartWith("UF inválida");
    }

    [Fact]
    public async Task Post_without_a_required_field_returns_400_validation_problem()
    {
        var response = await _client.PostAsJsonAsync("/api/Cidade", new { uf = "SP" }, Ct);

        var problem = await response.ShouldBeProblemAsync(HttpStatusCode.BadRequest);
        problem.Extensions.ShouldContainKey("errors");
    }

    [Fact]
    public async Task Get_returns_the_created_cities()
    {
        var cidade = await _client.CreateCidadeAsync("Recife", "PE");

        var cidades = await _client.GetFromJsonAsync<List<CidadeResponse>>("/api/Cidade", Ct);

        cidades.ShouldNotBeNull();
        cidades.ShouldContain(cidade);
    }

    [Fact]
    public async Task Get_by_id_lists_the_people_of_the_city()
    {
        var cidade = await _client.CreateCidadeAsync("Curitiba", "PR");
        var pessoa = await _client.CreatePessoaAsync(cidade.Id);

        var details = await _client.GetFromJsonAsync<CidadeDetailsResponse>($"/api/Cidade/{cidade.Id}", Ct);

        details.ShouldNotBeNull();
        details.Pessoas.ShouldHaveSingleItem().ShouldBe(new PessoaDaCidadeResponse(pessoa.Id, pessoa.Nome));
    }

    [Fact]
    public async Task Get_by_unknown_id_returns_404_problem_details()
    {
        var response = await _client.GetAsync("/api/Cidade/999999", Ct);

        var problem = await response.ShouldBeProblemAsync(HttpStatusCode.NotFound);
        problem.Detail.ShouldBe("Cidade com id 999999 não foi encontrada.");
    }

    [Fact]
    public async Task Put_updates_the_city()
    {
        var cidade = await _client.CreateCidadeAsync("Santos", "SP");

        var response = await _client.PutAsJsonAsync($"/api/Cidade/{cidade.Id}", new UpdateCidadeRequest("Salvador", "BA"), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var updated = await response.Content.ReadFromJsonAsync<CidadeResponse>(Ct);
        updated.ShouldBe(new CidadeResponse(cidade.Id, "Salvador", "BA"));
    }

    [Fact]
    public async Task Put_on_unknown_id_returns_404()
    {
        var response = await _client.PutAsJsonAsync("/api/Cidade/999999", new UpdateCidadeRequest("Salvador", "BA"), Ct);

        await response.ShouldBeProblemAsync(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_returns_204_and_the_city_is_gone()
    {
        var cidade = await _client.CreateCidadeAsync("Natal", "RN");

        var response = await _client.DeleteAsync($"/api/Cidade/{cidade.Id}", Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await _client.GetAsync($"/api/Cidade/{cidade.Id}", Ct)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_cascades_to_the_people_of_the_city()
    {
        var cidade = await _client.CreateCidadeAsync("Manaus", "AM");
        var pessoa = await _client.CreatePessoaAsync(cidade.Id);

        (await _client.DeleteAsync($"/api/Cidade/{cidade.Id}", Ct)).StatusCode.ShouldBe(HttpStatusCode.NoContent);

        (await _client.GetAsync($"/api/Pessoa/{pessoa.Id}", Ct)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_on_unknown_id_returns_404()
    {
        var response = await _client.DeleteAsync("/api/Cidade/999999", Ct);

        await response.ShouldBeProblemAsync(HttpStatusCode.NotFound);
    }
}
