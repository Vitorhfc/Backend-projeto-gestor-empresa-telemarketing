using Backend.Shared.Exceptions;

namespace Backend.Application.Validations;

/// <summary>
/// Traduz nomes de constraint do esquema (ux_*, fk_*, ck_*) para mensagens de negócio.
/// O nome técnico nunca chega à resposta HTTP; fica apenas em DetalheTecnico, destinado ao log.
/// </summary>
internal static class RestricoesBanco
{
    private static readonly Dictionary<string, string> Mensagens = new(StringComparer.Ordinal)
    {
        ["ck_empresa_cnpj"] = "O CNPJ deve conter exatamente 14 dígitos.",
        ["ux_empresa_cnpj"] = "O CNPJ já está cadastrado em outra empresa.",
        ["fk_tenant_empresa"] = "A empresa informada não existe.",
        ["ux_tenant_empresa"] = "Esta empresa já possui um tenant.",
        ["fk_tenantcli_tenant"] = "O tenant informado não existe.",
        ["fk_tenantcli_empresa"] = "A empresa informada não existe.",
        ["ux_tenantcli_par"] = "Esta empresa já é cliente deste tenant.",
        ["fk_usuarios_tenant"] = "O tenant informado não existe.",
        ["fk_usuarios_empresa"] = "A empresa informada não existe.",
        ["ux_usuarios_empresa_login"] = "Já existe um usuário com este login nesta empresa.",
        ["ux_usuarios_supremo_login"] = "Já existe um usuário supremo com este login.",
        ["ck_usuarios_escopo"] = "Informe tenant e empresa em conjunto, ou nenhum dos dois.",
        ["ck_usuarios_supremo"] = "Somente o usuário sem empresa pode ter o perfil SUPREMO.",
        ["ck_usuarios_perfil"] = "O perfil informado não é um dos valores aceitos."
    };

    public static async Task<T> ExecutarAsync<T>(Func<Task<T>> operacao)
    {
        try
        {
            return await operacao();
        }
        catch (ConflitoIntegridadeException ex)
        {
            throw Traduzir(ex);
        }
    }

    public static async Task ExecutarAsync(Func<Task> operacao)
    {
        try
        {
            await operacao();
        }
        catch (ConflitoIntegridadeException ex)
        {
            throw Traduzir(ex);
        }
    }

    private static ConflitoIntegridadeException Traduzir(ConflitoIntegridadeException ex)
    {
        if (ex.Restricao is null || !Mensagens.TryGetValue(ex.Restricao, out var mensagem))
        {
            return ex;
        }

        return new ConflitoIntegridadeException(mensagem, ex.DetalheTecnico, ex.Restricao, ex.Codigo);
    }
}
