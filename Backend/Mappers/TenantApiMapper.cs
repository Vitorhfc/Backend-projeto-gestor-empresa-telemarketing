using Backend.Api.DTOs.Requests;
using Backend.Api.DTOs.Responses;
using Backend.Shared.Contracts;

namespace Backend.Api.Mappers;

public static class TenantApiMapper
{
    public static TenantEntradaContrato ParaContrato(TenantRequestDto request)
    {
        return new TenantEntradaContrato(
            IdEmpresa: request.IdEmpresa,
            Bucket: request.Bucket,
            FlgAtivo: request.FlgAtivo);
    }

    public static TenantResponseDto ParaResposta(TenantContrato contrato)
    {
        return new TenantResponseDto
        {
            IdTenant = contrato.IdTenant,
            IdEmpresa = contrato.IdEmpresa,
            Bucket = contrato.Bucket,
            FlgAtivo = contrato.FlgAtivo,
            DtCriacao = contrato.DtCriacao
        };
    }
}
