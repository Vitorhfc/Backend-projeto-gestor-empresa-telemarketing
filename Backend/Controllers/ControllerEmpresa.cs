using Backend.Api.DTOs.Requests;
using Backend.Api.DTOs.Responses;
using Backend.Api.Mappers;
using Backend.Shared.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Api.Controllers;

[ApiController]
[Route("api/empresa")]
[Produces("application/json")]
public class ControllerEmpresa : ControllerBase
{
    private readonly IEmpresaService _service;

    public ControllerEmpresa(IEmpresaService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<EmpresaResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var empresas = await _service.ListarAsync(cancellationToken);

        return Ok(empresas.Select(EmpresaApiMapper.ParaResposta));
    }

    [HttpGet("{idEmpresa:long}")]
    [ProducesResponseType(typeof(EmpresaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(long idEmpresa, CancellationToken cancellationToken)
    {
        var empresa = await _service.ObterAsync(idEmpresa, cancellationToken);

        return Ok(EmpresaApiMapper.ParaResposta(empresa));
    }

    [HttpPost]
    [ProducesResponseType(typeof(EmpresaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar([FromBody] EmpresaRequestDto request, CancellationToken cancellationToken)
    {
        var criado = await _service.CriarAsync(EmpresaApiMapper.ParaContrato(request), cancellationToken);
        var resposta = EmpresaApiMapper.ParaResposta(criado);

        return CreatedAtAction(nameof(Obter), new { idEmpresa = criado.IdEmpresa }, resposta);
    }

    [HttpPut("{idEmpresa:long}")]
    [ProducesResponseType(typeof(EmpresaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Atualizar(long idEmpresa, [FromBody] EmpresaRequestDto request, CancellationToken cancellationToken)
    {
        var atualizado = await _service.AtualizarAsync(idEmpresa, EmpresaApiMapper.ParaContrato(request), cancellationToken);

        return Ok(EmpresaApiMapper.ParaResposta(atualizado));
    }

    [HttpDelete("{idEmpresa:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Excluir(long idEmpresa, CancellationToken cancellationToken)
    {
        await _service.ExcluirAsync(idEmpresa, cancellationToken);

        return NoContent();
    }
}
