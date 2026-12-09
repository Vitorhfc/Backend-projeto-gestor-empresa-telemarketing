namespace Backend.Domain.Entities;

public sealed record Usuario(
    long IdUsuario,
    long? IdTenant,
    long? IdEmpresa,
    string Nome,
    string Login,
    string SenhaHash,
    string Perfil,
    bool FlgAtivo,
    DateTimeOffset? DtUltimoLogin,
    DateTimeOffset DtCriacao,
    DateTimeOffset DtAtualizacao)
{
    public const int TamanhoMaximoNome = 200;
    public const int TamanhoMaximoLogin = 100;
    public const int TamanhoMinimoSenha = 8;
}
