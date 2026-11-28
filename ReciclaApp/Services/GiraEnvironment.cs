using System.Reflection;

namespace ReciclaApp.Services;

public static class GiraEnvironment
{
    public static string Name { get; } = (ReadMetadata("GiraEnvironment") ?? throw new InvalidOperationException("Falta el ambiente de compilación GIRA.")).ToUpperInvariant();
    public static Uri ApiBaseUri { get; } = CreateBaseUri();

    public static string DisplayName => Name switch
    {
        "DEV" => "Desarrollo (DEV)",
        "E2E" => "Ambiente de pruebas (E2E)",
        "PRD" => "Producción",
        _ => throw new InvalidOperationException("Ambiente GIRA no válido.")
    };

    private static string? ReadMetadata(string name) =>
        typeof(GiraEnvironment).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(attribute => attribute.Key == name)?.Value;

    private static Uri CreateBaseUri()
    {
        var url = ReadMetadata("GiraApiBaseUrl");
        if (Name == "DEV" && string.IsNullOrWhiteSpace(url))
        {
#if ANDROID
            url = "http://10.0.2.2:5298/";
#else
            url = "http://localhost:5298/";
#endif
        }

        if (Name is not ("DEV" or "E2E" or "PRD") ||
            string.IsNullOrWhiteSpace(url) ||
            !Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttps &&
             !(Name == "DEV" && uri.Scheme == Uri.UriSchemeHttp)) ||
            !string.IsNullOrEmpty(uri.Query) ||
            !string.IsNullOrEmpty(uri.Fragment) ||
            !string.IsNullOrEmpty(uri.UserInfo))
        {
            throw new InvalidOperationException("URL de API no válida para el ambiente GIRA: " + Name);
        }

        return new Uri(uri.AbsoluteUri.TrimEnd('/') + "/", UriKind.Absolute);
    }

    // The API stores evidence paths relative to the application (e.g. /uploads/...).
    // Removing the leading slash preserves IIS's /GiraApi/ application path.
    public static Uri? ResolveEvidenceUri(string? url, Uri? baseAddress)
    {
        if (string.IsNullOrWhiteSpace(url))
            return null;

        var value = url.Trim();

        if (Uri.TryCreate(value, UriKind.Absolute, out var absolute) &&
            absolute.Scheme is "http" or "https")
        {
            return Name != "DEV" && absolute.Scheme != Uri.UriSchemeHttps ? null : absolute;
        }

        if (baseAddress is null || value.StartsWith("//", StringComparison.Ordinal) ||
            value.Contains('\\'))
            return null;

        var relative = value.TrimStart('/');
        if (!relative.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase))
            return null;

        if (!Uri.TryCreate(baseAddress, relative, out var result) ||
            !baseAddress.IsBaseOf(result))
            return null;

        return result;
    }
}
