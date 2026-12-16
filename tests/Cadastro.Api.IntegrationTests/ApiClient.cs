using System.Net;
using System.Net.Http.Json;
using Cadastro.Application.Cidades;
using Cadastro.Application.Pessoas;
using Microsoft.AspNetCore.Mvc;

namespace Cadastro.Api.IntegrationTests;

internal static class ApiClient
{
    public const string ValidCpf = "529.982.247-25";
    public const string OtherValidCpf = "111.444.777-35";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public static async Task<CidadeResponse> CreateCidadeAsync(this HttpClient client, string nome = "Campinas", string uf = "SP")
    {
        var response = await client.PostAsJsonAsync("/api/Cidade", new CreateCidadeRequest(nome, uf), Ct);
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<CidadeResponse>(Ct))!;
    }

    public static async Task<PessoaResponse> CreatePessoaAsync(this HttpClient client, int cidadeId, string nome = "Maria Silva", string cpf = ValidCpf, int idade = 30)
    {
        var response = await client.PostAsJsonAsync("/api/Pessoa", new CreatePessoaRequest(nome, cpf, idade, cidadeId), Ct);
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<PessoaResponse>(Ct))!;
    }

    public static async Task<ProblemDetails> ShouldBeProblemAsync(this HttpResponseMessage response, HttpStatusCode status)
    {
        response.StatusCode.ShouldBe(status);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(Ct);
        problem.ShouldNotBeNull();
        problem.Status.ShouldBe((int)status);
        return problem;
    }
}
