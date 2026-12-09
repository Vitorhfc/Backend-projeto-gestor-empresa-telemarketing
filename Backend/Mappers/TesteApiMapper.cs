using Backend.Api.DTOs.Requests;
using Backend.Api.DTOs.Responses;
using Backend.Shared.Contracts;

namespace Backend.Api.Mappers;

public static class TesteApiMapper
{
    public static TesteEntradaContrato ParaContrato(TesteRequestDto request)
    {
        return new TesteEntradaContrato(
            CorrelacaoId: request.CorrelacaoId,
            Origem: request.Origem);
    }

    public static TesteResponseDto ParaResposta(TesteResultadoContrato contrato)
    {
        return new TesteResponseDto
        {
            Resultado = contrato.Resultado,
            Descricao = contrato.Descricao,
            CorrelacaoId = contrato.CorrelacaoId
        };
    }
}
