using System.Net;
using System.Net.Http.Json;
using Cadastro.Application.Pessoas;

namespace Cadastro.Api.IntegrationTests;

public sealed class PessoaEndpointsTests(CadastroApiFactory factory) : IClassFixture<CadastroApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Post_returns_201_with_location_and_stores_the_cpf_as_digits()
    {
        var cidade = await _client.CreateCidadeAsync();

        var response = await _client.PostAsJsonAsync("/api/Pessoa", new CreatePessoaRequest("Maria Silva", ApiClient.ValidCpf, 30, cidade.Id), Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<PessoaResponse>(Ct);
        created.ShouldNotBeNull();
        created.Cpf.ShouldBe("52998224725");
        created.Cidade.ShouldBe(cidade);
        response.Headers.Location!.AbsolutePath.ShouldBe($"/api/Pessoa/{created.Id}");
    }

    [Fact]
    public async Task Post_with_an_invalid_cpf_returns_400()
    {
        var cidade = await _client.CreateCidadeAsync();

        var response = await _client.PostAsJsonAsync("/api/Pessoa", new CreatePessoaRequest("Maria", "123.456.789-00", 30, cidade.Id), Ct);

        var problem = await response.ShouldBeProblemAsync(HttpStatusCode.BadRequest);
        problem.Detail.ShouldBe("CPF inválido.");
    }

    [Fact]
    public async Task Post_with_a_non_positive_age_returns_400()
    {
        var cidade = await _client.CreateCidadeAsync();

        var response = await _client.PostAsJsonAsync("/api/Pessoa", new CreatePessoaRequest("Maria", ApiClient.ValidCpf, -1, cidade.Id), Ct);

        var problem = await response.ShouldBeProblemAsync(HttpStatusCode.BadRequest);
        problem.Detail.ShouldBe("A idade deve ser maior que zero.");
    }

    [Fact]
    public async Task Post_with_an_unknown_city_returns_400()
    {
        var response = await _client.PostAsJsonAsync("/api/Pessoa", new CreatePessoaRequest("Maria", ApiClient.ValidCpf, 30, 999999), Ct);

        var problem = await response.ShouldBeProblemAsync(HttpStatusCode.BadRequest);
        problem.Detail.ShouldBe("A cidade informada não existe.");
    }

    [Fact]
    public async Task Get_returns_people_with_their_city()
    {
        var cidade = await _client.CreateCidadeAsync("Fortaleza", "CE");
        var pessoa = await _client.CreatePessoaAsync(cidade.Id, "João");

        var pessoas = await _client.GetFromJsonAsync<List<PessoaResponse>>("/api/Pessoa", Ct);

        pessoas.ShouldNotBeNull();
        pessoas.ShouldContain(p => p.Id == pessoa.Id && p.Cidade.Nome == "Fortaleza");
    }

    [Fact]
    public async Task Get_by_id_returns_the_person()
    {
        var cidade = await _client.CreateCidadeAsync();
        var pessoa = await _client.CreatePessoaAsync(cidade.Id);

        var fetched = await _client.GetFromJsonAsync<PessoaResponse>($"/api/Pessoa/{pessoa.Id}", Ct);

        fetched.ShouldBe(pessoa);
    }

    [Fact]
    public async Task Get_by_unknown_id_returns_404_problem_details()
    {
        var response = await _client.GetAsync("/api/Pessoa/999999", Ct);

        var problem = await response.ShouldBeProblemAsync(HttpStatusCode.NotFound);
        problem.Detail.ShouldBe("Pessoa com id 999999 não foi encontrada.");
    }

    [Fact]
    public async Task Put_updates_the_person_and_can_move_them_to_another_city()
    {
        var origem = await _client.CreateCidadeAsync("Campinas", "SP");
        var destino = await _client.CreateCidadeAsync("Recife", "PE");
        var pessoa = await _client.CreatePessoaAsync(origem.Id);

        var response = await _client.PutAsJsonAsync(
            $"/api/Pessoa/{pessoa.Id}",
            new UpdatePessoaRequest("Maria Souza", ApiClient.OtherValidCpf, 31, destino.Id),
            Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var updated = await response.Content.ReadFromJsonAsync<PessoaResponse>(Ct);
        updated.ShouldBe(new PessoaResponse(pessoa.Id, "Maria Souza", "11144477735", 31, destino));
    }

    [Fact]
    public async Task Put_with_invalid_data_returns_400_and_keeps_the_person_unchanged()
    {
        var cidade = await _client.CreateCidadeAsync();
        var pessoa = await _client.CreatePessoaAsync(cidade.Id);

        var response = await _client.PutAsJsonAsync($"/api/Pessoa/{pessoa.Id}", new UpdatePessoaRequest("Outro", "000", 31, cidade.Id), Ct);

        await response.ShouldBeProblemAsync(HttpStatusCode.BadRequest);
        (await _client.GetFromJsonAsync<PessoaResponse>($"/api/Pessoa/{pessoa.Id}", Ct)).ShouldBe(pessoa);
    }

    [Fact]
    public async Task Put_on_unknown_id_returns_404()
    {
        var cidade = await _client.CreateCidadeAsync();

        var response = await _client.PutAsJsonAsync("/api/Pessoa/999999", new UpdatePessoaRequest("Maria", ApiClient.ValidCpf, 30, cidade.Id), Ct);

        await response.ShouldBeProblemAsync(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_returns_204_and_the_person_is_gone()
    {
        var cidade = await _client.CreateCidadeAsync();
        var pessoa = await _client.CreatePessoaAsync(cidade.Id);

        var response = await _client.DeleteAsync($"/api/Pessoa/{pessoa.Id}", Ct);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await _client.GetAsync($"/api/Pessoa/{pessoa.Id}", Ct)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_on_unknown_id_returns_404()
    {
        var response = await _client.DeleteAsync("/api/Pessoa/999999", Ct);

        await response.ShouldBeProblemAsync(HttpStatusCode.NotFound);
    }
}
