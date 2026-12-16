using Cadastro.Application.Cidades;
using Microsoft.AspNetCore.Mvc;

namespace Cadastro.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class CidadeController(ICidadeService service) : ControllerBase
{
    /// <summary>Lists all cities.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CidadeResponse>>(StatusCodes.Status200OK)]
    public Task<IReadOnlyList<CidadeResponse>> GetAll(CancellationToken cancellationToken) =>
        service.GetAllAsync(cancellationToken);

    /// <summary>Gets a city and the people who live in it.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<CidadeDetailsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<CidadeDetailsResponse> GetById(int id, CancellationToken cancellationToken) =>
        service.GetByIdAsync(id, cancellationToken);

    /// <summary>Creates a city.</summary>
    [HttpPost]
    [ProducesResponseType<CidadeResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CidadeResponse>> Create(CreateCidadeRequest request, CancellationToken cancellationToken)
    {
        var cidade = await service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = cidade.Id }, cidade);
    }

    /// <summary>Updates a city.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<CidadeResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<CidadeResponse> Update(int id, UpdateCidadeRequest request, CancellationToken cancellationToken) =>
        service.UpdateAsync(id, request, cancellationToken);

    /// <summary>Deletes a city (and, through the foreign key cascade, the people linked to it).</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
