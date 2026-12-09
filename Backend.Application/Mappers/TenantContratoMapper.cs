using Backend.Domain.Entities;
using Backend.Shared.Contracts;

namespace Backend.Application.Mappers;

internal static class TenantContratoMapper
{
    public static TenantContrato ParaContrato(this Tenant tenant)
    {
        return new TenantContrato(
            IdTenant: tenant.IdTenant,
            IdEmpresa: tenant.IdEmpresa,
            Bucket: tenant.Bucket,
            FlgAtivo: tenant.FlgAtivo,
            DtCriacao: tenant.DtCriacao);
    }

    public static Tenant ParaEntidade(this TenantEntradaContrato entrada, DateTimeOffset agora)
    {
        return new Tenant(
            IdTenant: 0,
            IdEmpresa: entrada.IdEmpresa,
            Bucket: entrada.Bucket,
            FlgAtivo: entrada.FlgAtivo,
            DtCriacao: agora);
    }

    public static Tenant AplicarEdicao(this Tenant atual, long idTenant, TenantEntradaContrato entrada)
    {
        return atual with
        {
            IdTenant = idTenant,
            IdEmpresa = entrada.IdEmpresa,
            Bucket = entrada.Bucket,
            FlgAtivo = entrada.FlgAtivo
        };
    }
}
