using Backend.Api.DTOs.Requests;
using Backend.Api.DTOs.Responses;
using Backend.Api.Mappers;
using Backend.Shared.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Api.Controllers;

[ApiController]
[Route("api/tenant")]
[Produces("application/json")]
public class ControllerTenant : ControllerBase
{
    private readonly ITenantService _service;

    public ControllerTenant(ITenantService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TenantResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var tenants = await _service.ListarAsync(cancellationToken);

        return Ok(tenants.Select(TenantApiMapper.ParaResposta));
    }

    [HttpGet("{idTenant:long}")]
    [ProducesResponseType(typeof(TenantResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(long idTenant, CancellationToken cancellationToken)
    {
        var tenant = await _service.ObterAsync(idTenant, cancellationToken);

        return Ok(TenantApiMapper.ParaResposta(tenant));
    }

    [HttpPost]
    [ProducesResponseType(typeof(TenantResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar([FromBody] TenantRequestDto request, CancellationToken cancellationToken)
    {
        var criado = await _service.CriarAsync(TenantApiMapper.ParaContrato(request), cancellationToken);
        var resposta = TenantApiMapper.ParaResposta(criado);

        return CreatedAtAction(nameof(Obter), new { idTenant = criado.IdTenant }, resposta);
    }

    [HttpPut("{idTenant:long}")]
    [ProducesResponseType(typeof(TenantResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Atualizar(long idTenant, [FromBody] TenantRequestDto request, CancellationToken cancellationToken)
    {
        var atualizado = await _service.AtualizarAsync(idTenant, TenantApiMapper.ParaContrato(request), cancellationToken);

        return Ok(TenantApiMapper.ParaResposta(atualizado));
    }

    [HttpDelete("{idTenant:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Excluir(long idTenant, CancellationToken cancellationToken)
    {
        await _service.ExcluirAsync(idTenant, cancellationToken);

        return NoContent();
    }
}
