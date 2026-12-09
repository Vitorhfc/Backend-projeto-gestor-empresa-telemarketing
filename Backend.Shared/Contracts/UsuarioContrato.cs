namespace Backend.Shared.Contracts;

/// <summary>Leitura de usuário. Não carrega credencial: o hash permanece nas camadas internas.</summary>
public sealed record UsuarioContrato(
    long IdUsuario,
    long? IdTenant,
    long? IdEmpresa,
    string Nome,
    string Login,
    string Perfil,
    bool FlgAtivo,
    DateTimeOffset? DtUltimoLogin,
    DateTimeOffset DtCriacao,
    DateTimeOffset DtAtualizacao);
