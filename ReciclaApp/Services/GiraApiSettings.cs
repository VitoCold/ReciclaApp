using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace ReciclaApp.Services;

public sealed record GiraApiSettings(string EnvironmentName, Uri BaseAddress)
{
    public static GiraApiSettings Load()
    {
        var metadata = typeof(GiraApiSettings).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .ToDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal);
        var environment = metadata.GetValueOrDefault("GiraEnvironment") ?? "";
        var address = metadata.GetValueOrDefault("GiraApiBaseUrl") ?? "";

        if (environment is not ("DEV" or "E2E" or "PRD") ||
            !Uri.TryCreate(address.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttps && (environment != "DEV" || uri.Scheme != Uri.UriSchemeHttp)) ||
            !string.IsNullOrEmpty(uri.UserInfo) || !string.IsNullOrEmpty(uri.Query) ||
            !string.IsNullOrEmpty(uri.Fragment))
            throw new InvalidOperationException("Configuración de conexión GIRA inválida.");

        var normalized = new Uri(uri.AbsoluteUri.TrimEnd('/') + "/");
        if (environment == "PRD" && (normalized.IsLoopback ||
            normalized.Host == "10.0.2.2"))
            throw new InvalidOperationException("PRD requiere una URL de producción, no una dirección local.");

        return new GiraApiSettings(environment, normalized);
    }

    // No enviar tokens de una instalación de pruebas a otra API.
    public string SessionTokenKey => "gira_access_token_" + Convert.ToHexString(
        SHA256.HashData(Encoding.UTF8.GetBytes(EnvironmentName + "|" + BaseAddress.AbsoluteUri)));
}
