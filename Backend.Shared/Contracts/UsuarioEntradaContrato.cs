namespace Backend.Shared.Contracts;

/// <summary>
/// Entrada de usuário. Senha é obrigatória no cadastro e opcional na edição
/// (null mantém o hash atual); o hash nunca entra nem sai por aqui.
/// </summary>
public sealed record UsuarioEntradaContrato(
    long? IdTenant,
    long? IdEmpresa,
    string Nome,
    string Login,
    string? Senha,
    string? Perfil,
    bool FlgAtivo);
