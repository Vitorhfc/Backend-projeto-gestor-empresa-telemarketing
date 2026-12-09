using Backend.Api.DTOs.Requests;
using Backend.Api.DTOs.Responses;
using Backend.Api.Mappers;
using Backend.Shared.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Api.Controllers;

[ApiController]
[Route("api/teste")]
[Produces("application/json")]
public class ControllerTeste : ControllerBase
{
    private readonly ITesteService _service;

    public ControllerTeste(ITesteService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(TesteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Executar([FromQuery] TesteRequestDto request, CancellationToken cancellationToken)
    {
        var entrada = TesteApiMapper.ParaContrato(request);
        var resultado = await _service.ExecutarAsync(entrada, cancellationToken);

        return Ok(TesteApiMapper.ParaResposta(resultado));
    }
}
