using Backend.Api.DTOs.Requests;
using Backend.Api.DTOs.Responses;
using Backend.Shared.Contracts;

namespace Backend.Api.Mappers;

public static class EmpresaApiMapper
{
    public static EmpresaEntradaContrato ParaContrato(EmpresaRequestDto request)
    {
        return new EmpresaEntradaContrato(
            RazaoSocial: request.RazaoSocial,
            NomeFantasia: request.NomeFantasia,
            Cnpj: request.Cnpj,
            Email: request.Email,
            Telefone: request.Telefone,
            FlgAtivo: request.FlgAtivo);
    }

    public static EmpresaResponseDto ParaResposta(EmpresaContrato contrato)
    {
        return new EmpresaResponseDto
        {
            IdEmpresa = contrato.IdEmpresa,
            RazaoSocial = contrato.RazaoSocial,
            NomeFantasia = contrato.NomeFantasia,
            Cnpj = contrato.Cnpj,
            Email = contrato.Email,
            Telefone = contrato.Telefone,
            FlgAtivo = contrato.FlgAtivo,
            DtCriacao = contrato.DtCriacao,
            DtAtualizacao = contrato.DtAtualizacao
        };
    }
}
