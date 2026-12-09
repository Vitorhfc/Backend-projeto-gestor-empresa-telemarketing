using Backend.Domain.Entities;
using Backend.Shared.Contracts;

namespace Backend.Application.Mappers;

internal static class TenantClienteContratoMapper
{
    public static TenantClienteContrato ParaContrato(this TenantCliente vinculo)
    {
        return new TenantClienteContrato(
            IdTenantCliente: vinculo.IdTenantCliente,
            IdTenant: vinculo.IdTenant,
            IdEmpresa: vinculo.IdEmpresa,
            FlgAtivo: vinculo.FlgAtivo,
            DtCriacao: vinculo.DtCriacao);
    }

    public static TenantCliente ParaEntidade(this TenantClienteEntradaContrato entrada, DateTimeOffset agora)
    {
        return new TenantCliente(
            IdTenantCliente: 0,
            IdTenant: entrada.IdTenant,
            IdEmpresa: entrada.IdEmpresa,
            FlgAtivo: entrada.FlgAtivo,
            DtCriacao: agora);
    }

    public static TenantCliente AplicarEdicao(this TenantCliente atual, long idTenantCliente, TenantClienteEntradaContrato entrada)
    {
        return atual with
        {
            IdTenantCliente = idTenantCliente,
            IdTenant = entrada.IdTenant,
            IdEmpresa = entrada.IdEmpresa,
            FlgAtivo = entrada.FlgAtivo
        };
    }
}
