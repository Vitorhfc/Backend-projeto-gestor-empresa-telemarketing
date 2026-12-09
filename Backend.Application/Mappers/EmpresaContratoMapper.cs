using Backend.Domain.Entities;
using Backend.Shared.Contracts;

namespace Backend.Application.Mappers;

internal static class EmpresaContratoMapper
{
    public static EmpresaContrato ParaContrato(this Empresa empresa)
    {
        return new EmpresaContrato(
            IdEmpresa: empresa.IdEmpresa,
            RazaoSocial: empresa.RazaoSocial,
            NomeFantasia: empresa.NomeFantasia,
            Cnpj: empresa.Cnpj,
            Email: empresa.Email,
            Telefone: empresa.Telefone,
            FlgAtivo: empresa.FlgAtivo,
            DtCriacao: empresa.DtCriacao,
            DtAtualizacao: empresa.DtAtualizacao);
    }

    public static Empresa ParaEntidade(this EmpresaEntradaContrato entrada, DateTimeOffset agora)
    {
        return new Empresa(
            IdEmpresa: 0,
            RazaoSocial: entrada.RazaoSocial,
            NomeFantasia: entrada.NomeFantasia,
            Cnpj: entrada.Cnpj,
            Email: entrada.Email,
            Telefone: entrada.Telefone,
            FlgAtivo: entrada.FlgAtivo,
            DtCriacao: agora,
            DtAtualizacao: agora);
    }

    public static Empresa AplicarEdicao(this Empresa atual, long idEmpresa, EmpresaEntradaContrato entrada, DateTimeOffset agora)
    {
        return atual with
        {
            IdEmpresa = idEmpresa,
            RazaoSocial = entrada.RazaoSocial,
            NomeFantasia = entrada.NomeFantasia,
            Cnpj = entrada.Cnpj,
            Email = entrada.Email,
            Telefone = entrada.Telefone,
            FlgAtivo = entrada.FlgAtivo,
            DtAtualizacao = agora
        };
    }
}
