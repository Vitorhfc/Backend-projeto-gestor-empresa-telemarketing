using Backend.Api.DTOs.Requests;
using Backend.Api.DTOs.Responses;
using Backend.Api.Mappers;
using Backend.Shared.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Api.Controllers;

[ApiController]
[Route("api/usuario")]
[Produces("application/json")]
public class ControllerUsuario : ControllerBase
{
    private readonly IUsuarioService _service;

    public ControllerUsuario(IUsuarioService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<UsuarioResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var usuarios = await _service.ListarAsync(cancellationToken);

        return Ok(usuarios.Select(UsuarioApiMapper.ParaResposta));
    }

    [HttpGet("{idUsuario:long}")]
    [ProducesResponseType(typeof(UsuarioResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(long idUsuario, CancellationToken cancellationToken)
    {
        var usuario = await _service.ObterAsync(idUsuario, cancellationToken);

        return Ok(UsuarioApiMapper.ParaResposta(usuario));
    }

    [HttpPost]
    [ProducesResponseType(typeof(UsuarioResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar([FromBody] UsuarioRequestDto request, CancellationToken cancellationToken)
    {
        var criado = await _service.CriarAsync(UsuarioApiMapper.ParaContrato(request), cancellationToken);
        var resposta = UsuarioApiMapper.ParaResposta(criado);

        return CreatedAtAction(nameof(Obter), new { idUsuario = criado.IdUsuario }, resposta);
    }

    [HttpPut("{idUsuario:long}")]
    [ProducesResponseType(typeof(UsuarioResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Atualizar(long idUsuario, [FromBody] UsuarioRequestDto request, CancellationToken cancellationToken)
    {
        var atualizado = await _service.AtualizarAsync(idUsuario, UsuarioApiMapper.ParaContrato(request), cancellationToken);

        return Ok(UsuarioApiMapper.ParaResposta(atualizado));
    }

    [HttpDelete("{idUsuario:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Excluir(long idUsuario, CancellationToken cancellationToken)
    {
        await _service.ExcluirAsync(idUsuario, cancellationToken);

        return NoContent();
    }
}
