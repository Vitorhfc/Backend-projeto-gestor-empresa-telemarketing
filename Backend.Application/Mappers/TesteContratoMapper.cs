using Backend.Domain.Entities;
using Backend.Shared.Contracts;

namespace Backend.Application.Mappers;

internal static class TesteContratoMapper
{
    /// <summary>DetalheInterno e RegistradoEmUtc são de uso interno e não entram no contrato público.</summary>
    public static TesteResultadoContrato ParaContrato(this ResultadoOperacao operacao)
    {
        return new TesteResultadoContrato(
            Resultado: operacao.Status,
            Descricao: operacao.Descricao,
            CorrelacaoId: operacao.CorrelacaoId);
    }
}
