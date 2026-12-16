using Cadastro.Application.Pessoas;
using Microsoft.AspNetCore.Mvc;

namespace Cadastro.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class PessoaController(IPessoaService service) : ControllerBase
{
    /// <summary>Lists all people with their city.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<PessoaResponse>>(StatusCodes.Status200OK)]
    public Task<IReadOnlyList<PessoaResponse>> GetAll(CancellationToken cancellationToken) =>
        service.GetAllAsync(cancellationToken);

    /// <summary>Gets a person by id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<PessoaResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<PessoaResponse> GetById(int id, CancellationToken cancellationToken) =>
        service.GetByIdAsync(id, cancellationToken);

    /// <summary>Creates a person. The CPF is validated and stored without punctuation.</summary>
    [HttpPost]
    [ProducesResponseType<PessoaResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PessoaResponse>> Create(CreatePessoaRequest request, CancellationToken cancellationToken)
    {
        var pessoa = await service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = pessoa.Id }, pessoa);
    }

    /// <summary>Updates a person.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<PessoaResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<PessoaResponse> Update(int id, UpdatePessoaRequest request, CancellationToken cancellationToken) =>
        service.UpdateAsync(id, request, cancellationToken);

    /// <summary>Deletes a person.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
