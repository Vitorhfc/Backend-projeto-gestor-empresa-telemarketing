namespace Backend.Shared.Contracts;

public sealed record EmpresaEntradaContrato(
    string RazaoSocial,
    string? NomeFantasia,
    string? Cnpj,
    string? Email,
    string? Telefone,
    bool FlgAtivo);
