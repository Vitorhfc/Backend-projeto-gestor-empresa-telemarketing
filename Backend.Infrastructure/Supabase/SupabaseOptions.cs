namespace Backend.Infrastructure.Supabase;

public sealed class SupabaseOptions
{
    public const string SecaoConfig = "Supabase";

    public const string ChaveAmbienteUrl = "SUPABASE_URL";

    public const string ChaveAmbienteServerKey = "SUPABASE_SERVER_KEY";

    public string Url { get; set; } = string.Empty;

    public string ServerKey { get; set; } = string.Empty;

    public bool Configurado => !string.IsNullOrWhiteSpace(Url) && !string.IsNullOrWhiteSpace(ServerKey);
}
