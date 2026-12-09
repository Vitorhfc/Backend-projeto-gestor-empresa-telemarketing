using Backend.Api.DTOs.Requests;
using Backend.Api.DTOs.Responses;
using Backend.Api.Mappers;
using Backend.Shared.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Api.Controllers;

[ApiController]
[Route("api/tenant-cliente")]
[Produces("application/json")]
public class ControllerTenantCliente : ControllerBase
{
    private readonly ITenantClienteService _service;

    public ControllerTenantCliente(ITenantClienteService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TenantClienteResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var tenantClientes = await _service.ListarAsync(cancellationToken);

        return Ok(tenantClientes.Select(TenantClienteApiMapper.ParaResposta));
    }

    [HttpGet("{idTenantCliente:long}")]
    [ProducesResponseType(typeof(TenantClienteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(long idTenantCliente, CancellationToken cancellationToken)
    {
        var tenantCliente = await _service.ObterAsync(idTenantCliente, cancellationToken);

        return Ok(TenantClienteApiMapper.ParaResposta(tenantCliente));
    }

    [HttpPost]
    [ProducesResponseType(typeof(TenantClienteResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar([FromBody] TenantClienteRequestDto request, CancellationToken cancellationToken)
    {
        var criado = await _service.CriarAsync(TenantClienteApiMapper.ParaContrato(request), cancellationToken);
        var resposta = TenantClienteApiMapper.ParaResposta(criado);

        return CreatedAtAction(nameof(Obter), new { idTenantCliente = criado.IdTenantCliente }, resposta);
    }

    [HttpPut("{idTenantCliente:long}")]
    [ProducesResponseType(typeof(TenantClienteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Atualizar(long idTenantCliente, [FromBody] TenantClienteRequestDto request, CancellationToken cancellationToken)
    {
        var atualizado = await _service.AtualizarAsync(idTenantCliente, TenantClienteApiMapper.ParaContrato(request), cancellationToken);

        return Ok(TenantClienteApiMapper.ParaResposta(atualizado));
    }

    [HttpDelete("{idTenantCliente:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Excluir(long idTenantCliente, CancellationToken cancellationToken)
    {
        await _service.ExcluirAsync(idTenantCliente, cancellationToken);

        return NoContent();
    }
}
