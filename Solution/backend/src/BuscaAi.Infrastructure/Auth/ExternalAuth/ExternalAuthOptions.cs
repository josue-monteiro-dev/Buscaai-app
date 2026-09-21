namespace BuscaAi.Infrastructure.Auth.ExternalAuth;

public class ExternalAuthOptions
{
    public const string SectionName = "ExternalAuth";

    public GoogleOptions Google { get; set; } = new();
    public MicrosoftOptions Microsoft { get; set; } = new();
    public AppleOptions Apple { get; set; } = new();

    public class GoogleOptions
    {
        public string ClientId { get; set; } = string.Empty;
    }

    public class MicrosoftOptions
    {
        public string ClientId { get; set; } = string.Empty;
        public string TenantId { get; set; } = "common";
    }

    public class AppleOptions
    {
        public string ClientId { get; set; } = string.Empty;
    }
}
