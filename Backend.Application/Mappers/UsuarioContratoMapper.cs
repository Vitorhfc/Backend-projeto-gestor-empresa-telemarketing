using Backend.Domain.Entities;
using Backend.Shared.Contracts;

namespace Backend.Application.Mappers;

internal static class UsuarioContratoMapper
{
    /// <summary>SenhaHash não aparece no contrato: credencial jamais atravessa a fronteira da API.</summary>
    public static UsuarioContrato ParaContrato(this Usuario usuario)
    {
        return new UsuarioContrato(
            IdUsuario: usuario.IdUsuario,
            IdTenant: usuario.IdTenant,
            IdEmpresa: usuario.IdEmpresa,
            Nome: usuario.Nome,
            Login: usuario.Login,
            Perfil: usuario.Perfil,
            FlgAtivo: usuario.FlgAtivo,
            DtUltimoLogin: usuario.DtUltimoLogin,
            DtCriacao: usuario.DtCriacao,
            DtAtualizacao: usuario.DtAtualizacao);
    }

    public static Usuario ParaEntidade(this UsuarioEntradaContrato entrada, string senhaHash, DateTimeOffset agora)
    {
        return new Usuario(
            IdUsuario: 0,
            IdTenant: entrada.IdTenant,
            IdEmpresa: entrada.IdEmpresa,
            Nome: entrada.Nome,
            Login: entrada.Login,
            SenhaHash: senhaHash,
            Perfil: entrada.Perfil ?? PerfilUsuario.Padrao,
            FlgAtivo: entrada.FlgAtivo,
            DtUltimoLogin: null,
            DtCriacao: agora,
            DtAtualizacao: agora);
    }

    public static Usuario AplicarEdicao(this Usuario atual, long idUsuario, UsuarioEntradaContrato entrada, string? senhaHash, DateTimeOffset agora)
    {
        return atual with
        {
            IdUsuario = idUsuario,
            IdTenant = entrada.IdTenant,
            IdEmpresa = entrada.IdEmpresa,
            Nome = entrada.Nome,
            Login = entrada.Login,
            SenhaHash = senhaHash ?? atual.SenhaHash,
            Perfil = entrada.Perfil ?? PerfilUsuario.Padrao,
            FlgAtivo = entrada.FlgAtivo,
            DtAtualizacao = agora
        };
    }
}
