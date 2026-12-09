namespace Backend.Domain.Entities;

/// <summary>Valores aceitos por ck_usuarios_perfil e ck_usuarios_supremo no esquema.</summary>
public static class PerfilUsuario
{
    public const string Supremo = "SUPREMO";
    public const string Admin = "ADMIN";
    public const string Gestor = "GESTOR";
    public const string Supervisor = "SUPERVISOR";
    public const string Operador = "OPERADOR";

    public const string Padrao = Operador;

    public static IReadOnlyList<string> Todos { get; } = [Supremo, Admin, Gestor, Supervisor, Operador];

    public static bool EValido(string? perfil) => perfil is not null && Todos.Contains(perfil);
}
