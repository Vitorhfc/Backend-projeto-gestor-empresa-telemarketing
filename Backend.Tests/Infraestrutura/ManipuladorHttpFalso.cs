using System.Net;
using System.Text;
using System.Text.Json;

namespace Backend.Tests.Infraestrutura;

/// <summary>Substituto do Supabase: registra o que foi enviado e devolve respostas combinadas no teste.</summary>
public sealed class ManipuladorHttpFalso : HttpMessageHandler
{
    private readonly Queue<(HttpStatusCode Status, string Corpo)> _respostas = new();

    public List<RequisicaoRegistrada> Requisicoes { get; } = [];

    public Exception? Lancar { get; set; }

    public ManipuladorHttpFalso Responder(HttpStatusCode status, string corpo)
    {
        _respostas.Enqueue((status, corpo));

        return this;
    }

    public ManipuladorHttpFalso ResponderJson(string corpo) => Responder(HttpStatusCode.OK, corpo);

    public ManipuladorHttpFalso ResponderErro(HttpStatusCode status, string codigo, string mensagem, string? detalhes = null)
        => Responder(
            status,
            JsonSerializer.Serialize(new
            {
                code = codigo,
                message = mensagem,
                details = detalhes,
                hint = (string?)null,
            }));

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var corpo = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);

        Requisicoes.Add(new RequisicaoRegistrada(
            request.Method.Method,
            request.RequestUri!.ToString(),
            corpo,
            ObterCabecalho(request, "Prefer"),
            ObterCabecalho(request, "apikey")));

        if (Lancar is not null)
        {
            throw Lancar;
        }

        var (status, resposta) = _respostas.Count > 0 ? _respostas.Dequeue() : (HttpStatusCode.OK, "[]");

        return new HttpResponseMessage(status)
        {
            Content = new StringContent(resposta, Encoding.UTF8, "application/json")
        };
    }

    private static string? ObterCabecalho(HttpRequestMessage request, string nome)
    {
        return request.Headers.TryGetValues(nome, out var valores) ? string.Join(",", valores) : null;
    }
}

public sealed record RequisicaoRegistrada(string Metodo, string Url, string? Corpo, string? Prefer, string? ChaveDeAcesso);
