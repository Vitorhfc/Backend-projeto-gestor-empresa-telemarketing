using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Backend.Shared.Exceptions;

namespace Backend.Infrastructure.Supabase;

/// <summary>
/// Cliente da Data API (PostgREST) do Supabase. Conhece apenas tabelas, colunas e
/// códigos SQL: nenhuma entidade de domínio ou contrato público aparece aqui.
/// Filtros são montados somente com nomes de coluna fixos e ids numéricos.
/// </summary>
public sealed class SupabaseRestClient(HttpClient httpClient)
{
    public const string CodigoDuplicidade = "23505";

    public const string CodigoChaveEstrangeira = "23503";

    public const string CodigoRestricaoCheck = "23514";

    public const string CodigoNaoNulo = "23502";

    public const string CodigoFormatoInvalido = "22P02";

    private const string PreferenciasEscrita = "return=representation, handling=strict";

    private static readonly JsonSerializerOptions OpcoesLeitura = new() { PropertyNameCaseInsensitive = true };

    private static readonly Regex RegexConstraint = new(@"constraint ""(?<nome>[^""]+)""", RegexOptions.NonBacktracking);

    public async Task<IReadOnlyList<T>> ListarAsync<T>(string tabela, string colunas, string? ordem = null, CancellationToken cancellationToken = default)
    {
        var parametros = new List<string>();

        if (colunas is not null)
        {
            parametros.Add($"select={colunas}");
        }

        if (ordem is not null)
        {
            parametros.Add($"order={ordem}");
        }

        var consulta = parametros.Count == 0 ? string.Empty : $"?{string.Join('&', parametros)}";

        using var resposta = await EnviarAsync(HttpMethod.Get, $"{tabela}{consulta}", corpo: null, cancellationToken: cancellationToken);

        return await LerListaAsync<T>(resposta, cancellationToken);
    }

    public async Task<T?> PrimeiroAsync<T>(string tabela, string colunas, string filtro, CancellationToken cancellationToken = default)
    {
        using var resposta = await EnviarAsync(HttpMethod.Get, $"{tabela}?select={colunas}&{filtro}", corpo: null, cancellationToken: cancellationToken);

        var itens = await LerListaAsync<T>(resposta, cancellationToken);

        return itens.Count > 0 ? itens[0] : default;
    }

    public async Task<T> InserirAsync<T>(string tabela, string colunas, IReadOnlyDictionary<string, object?> payload, CancellationToken cancellationToken = default)
    {
        using var resposta = await EnviarAsync(
            HttpMethod.Post,
            $"{tabela}?select={colunas}",
            corpo: payload,
            preferencias: PreferenciasEscrita,
            cancellationToken: cancellationToken);

        var itens = await LerListaAsync<T>(resposta, cancellationToken);

        if (itens.Count == 0)
        {
            throw new DependenciaIndisponivelException("O banco de dados não retornou o registro gravado.");
        }

        return itens[0];
    }

    public async Task<T?> AtualizarAsync<T>(
        string tabela,
        string colunas,
        string filtro,
        IReadOnlyDictionary<string, object?> payload,
        CancellationToken cancellationToken = default)
    {
        using var resposta = await EnviarAsync(
            new HttpMethod("PATCH"),
            $"{tabela}?select={colunas}&{filtro}",
            corpo: payload,
            preferencias: PreferenciasEscrita,
            cancellationToken: cancellationToken);

        var itens = await LerListaAsync<T>(resposta, cancellationToken);

        return itens.Count > 0 ? itens[0] : default;
    }

    public async Task<bool> ExcluirAsync(string tabela, string filtro, CancellationToken cancellationToken = default)
    {
        using var resposta = await EnviarAsync(
            HttpMethod.Delete,
            $"{tabela}?{filtro}",
            corpo: null,
            preferencias: PreferenciasEscrita,
            cancellationToken: cancellationToken);

        return (await LerListaAsync<JsonElement>(resposta, cancellationToken)).Count > 0;
    }

    private async Task<HttpResponseMessage> EnviarAsync(
        HttpMethod metodo,
        string caminho,
        IReadOnlyDictionary<string, object?>? corpo,
        string? preferencias = null,
        CancellationToken cancellationToken = default)
    {
        if (!httpClient.DefaultRequestHeaders.Contains("apikey"))
        {
            throw new DependenciaIndisponivelException(
                "O acesso ao banco de dados não está configurado neste ambiente.",
                $"Supabase:Url e a chave de serviço são obrigatórios ({SupabaseOptions.ChaveAmbienteUrl}/{SupabaseOptions.ChaveAmbienteServerKey}).");
        }

        using var request = new HttpRequestMessage(metodo, caminho);

        if (preferencias is not null)
        {
            request.Headers.TryAddWithoutValidation("Prefer", preferencias);
        }

        if (corpo is not null)
        {
            request.Content = new StringContent(JsonSerializer.Serialize(corpo), Encoding.UTF8, "application/json");
        }

        try
        {
            return await httpClient.SendAsync(request, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            throw new DependenciaIndisponivelException("Não foi possível concluir a comunicação com o banco de dados.", ex.Message, ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new DependenciaIndisponivelException("A comunicação com o banco de dados excediu o tempo limite.", ex.Message, ex);
        }
    }

    private static async Task<IReadOnlyList<T>> LerListaAsync<T>(HttpResponseMessage resposta, CancellationToken cancellationToken)
    {
        if (!await PermitirLeituraAsync(resposta, cancellationToken))
        {
            return [];
        }

        return await resposta.Content.ReadFromJsonAsync<List<T>>(OpcoesLeitura, cancellationToken) ?? [];
    }

    /// <summary>Traduz falhas do PostgREST em exceções da aplicação. Retorna false quando o recurso não existe.</summary>
    private static async Task<bool> PermitirLeituraAsync(HttpResponseMessage resposta, CancellationToken cancellationToken)
    {
        if (resposta.IsSuccessStatusCode)
        {
            return true;
        }

        if (resposta.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        var corpo = await resposta.Content.ReadAsStringAsync(cancellationToken);
        var erro = AnalisarErro(corpo);
        var detalhe = $"{(int)resposta.StatusCode} {resposta.StatusCode}: {erro?.Message ?? resposta.ReasonPhrase ?? "sem detalhe"}";
        var constraint = ExtrairConstraint(erro?.Message);

        if (resposta.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            throw new DependenciaIndisponivelException("O provedor de dados recusou a credencial informada.", detalhe);
        }

        if ((int)resposta.StatusCode >= 500)
        {
            throw new DependenciaIndisponivelException("O provedor de dados está indisponível no momento.", detalhe);
        }

        switch (erro?.Code)
        {
            case CodigoDuplicidade:
                throw new ConflitoIntegridadeException(
                    "Já existe um registro com os mesmos dados de identificação única.", detalhe, constraint);

            case CodigoChaveEstrangeira:
                throw new ConflitoIntegridadeException(
                    "O registro referencia um dado inexistente ou ainda está em uso por outros registros.", detalhe, constraint, "CONFLITO_VINCULO");

            case CodigoRestricaoCheck or CodigoNaoNulo or CodigoFormatoInvalido:
                throw new RegraDeDominioException("Os dados enviados violam uma regra de validação do banco de dados.", detalhe);

            default:
                throw new RegraDeDominioException("Os dados enviados não puderam ser processados pelo banco de dados.", detalhe);
        }
    }

    private static SupabaseErroResposta? AnalisarErro(string corpo)
    {
        try
        {
            return string.IsNullOrWhiteSpace(corpo) ? null : JsonSerializer.Deserialize<SupabaseErroResposta>(corpo, OpcoesLeitura);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static string? ExtrairConstraint(string? mensagem)
    {
        if (mensagem is null)
        {
            return null;
        }

        var nome = RegexConstraint.Match(mensagem).Groups["nome"].Value;

        return nome.Length > 0 ? nome : null;
    }
}
