using System.Text.Json.Serialization;

namespace Backend.Infrastructure.Supabase;

internal sealed class SupabaseErroResposta
{
    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("details")]
    public string? Details { get; set; }

    [JsonPropertyName("hint")]
    public string? Hint { get; set; }
}
