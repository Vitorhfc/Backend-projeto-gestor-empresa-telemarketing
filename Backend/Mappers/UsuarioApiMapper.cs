using Backend.Api.DTOs.Requests;
using Backend.Api.DTOs.Responses;
using Backend.Shared.Contracts;

namespace Backend.Api.Mappers;

public static class UsuarioApiMapper
{
    public static UsuarioEntradaContrato ParaContrato(UsuarioRequestDto request)
    {
        return new UsuarioEntradaContrato(
            IdTenant: request.IdTenant,
            IdEmpresa: request.IdEmpresa,
            Nome: request.Nome,
            Login: request.Login,
            Senha: request.Senha,
            Perfil: request.Perfil,
            FlgAtivo: request.FlgAtivo);
    }

    public static UsuarioResponseDto ParaResposta(UsuarioContrato contrato)
    {
        return new UsuarioResponseDto
        {
            IdUsuario = contrato.IdUsuario,
            IdTenant = contrato.IdTenant,
            IdEmpresa = contrato.IdEmpresa,
            Nome = contrato.Nome,
            Login = contrato.Login,
            Perfil = contrato.Perfil,
            FlgAtivo = contrato.FlgAtivo,
            DtUltimoLogin = contrato.DtUltimoLogin,
            DtCriacao = contrato.DtCriacao,
            DtAtualizacao = contrato.DtAtualizacao
        };
    }
}
