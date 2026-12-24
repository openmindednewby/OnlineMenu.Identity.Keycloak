namespace Identity.Keycloak.Services;

internal sealed class KeycloakSession
{
    public string Id { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public long Start { get; set; }
    public long LastAccess { get; set; }
    public Dictionary<string, string>? Clients { get; set; }
}
