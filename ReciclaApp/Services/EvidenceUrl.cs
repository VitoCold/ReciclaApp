namespace ReciclaApp.Services;

internal static class EvidenceUrl
{
    public static Uri? Resolve(string? url, Uri? baseAddress)
    {
        if (string.IsNullOrWhiteSpace(url))
            return null;
        if (Uri.TryCreate(url, UriKind.Absolute, out var absolute) &&
            (absolute.Scheme == Uri.UriSchemeHttp || absolute.Scheme == Uri.UriSchemeHttps))
            return absolute;
        if (baseAddress is null)
            return null;

        // /uploads/ corresponde al directorio virtual de la aplicación IIS.
        var relative = url.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase)
            ? url.TrimStart('/')
            : url;
        return Uri.TryCreate(baseAddress, relative, out var result) &&
               (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps)
            ? result : null;
    }
}
