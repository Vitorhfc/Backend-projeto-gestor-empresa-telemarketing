using Backend.Api.DTOs.Requests;
using Backend.Api.DTOs.Responses;
using Backend.Shared.Contracts;

namespace Backend.Api.Mappers;

public static class TenantClienteApiMapper
{
    public static TenantClienteEntradaContrato ParaContrato(TenantClienteRequestDto request)
    {
        return new TenantClienteEntradaContrato(
            IdTenant: request.IdTenant,
            IdEmpresa: request.IdEmpresa,
            FlgAtivo: request.FlgAtivo);
    }

    public static TenantClienteResponseDto ParaResposta(TenantClienteContrato contrato)
    {
        return new TenantClienteResponseDto
        {
            IdTenantCliente = contrato.IdTenantCliente,
            IdTenant = contrato.IdTenant,
            IdEmpresa = contrato.IdEmpresa,
            FlgAtivo = contrato.FlgAtivo,
            DtCriacao = contrato.DtCriacao
        };
    }
}
