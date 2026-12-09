namespace Backend.Shared.Contracts;

public sealed record EmpresaContrato(
    long IdEmpresa,
    string RazaoSocial,
    string? NomeFantasia,
    string? Cnpj,
    string? Email,
    string? Telefone,
    bool FlgAtivo,
    DateTimeOffset DtCriacao,
    DateTimeOffset DtAtualizacao);
