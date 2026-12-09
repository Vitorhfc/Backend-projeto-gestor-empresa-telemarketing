namespace Backend.Domain.Entities;

public sealed record Empresa(
    long IdEmpresa,
    string RazaoSocial,
    string? NomeFantasia,
    string? Cnpj,
    string? Email,
    string? Telefone,
    bool FlgAtivo,
    DateTimeOffset DtCriacao,
    DateTimeOffset DtAtualizacao)
{
    public const int TamanhoMaximoRazaoSocial = 200;
    public const int TamanhoMaximoNomeFantasia = 200;
    public const int TamanhoMaximoCnpj = 14;
    public const int TamanhoMaximoEmail = 200;
    public const int TamanhoMaximoTelefone = 20;

    /// <summary>ck_empresa_cnpj: CNPJ é opcional, mas quando existe tem 14 dígitos.</summary>
    public const string PatternCnpj = @"^[0-9]{14}$";
}
