namespace Recicla.Shared.Services;

/// <summary>Resuelve rutas de evidencias relativas a la raíz de la aplicación API.</summary>
public static class ApiUrlResolver
{
    public static Uri? ResolveEvidence(Uri? baseAddress, string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || baseAddress is null ||
            !baseAddress.IsAbsoluteUri)
            return null;

        var path = value.Trim();
        if (path.StartsWith("//", StringComparison.Ordinal) || path.Contains('\\'))
            return null;

        // Las evidencias pertenecen al servidor del ambiente seleccionado.
        if (Uri.TryCreate(path, UriKind.Absolute, out var absolute) &&
            (absolute.Scheme == Uri.UriSchemeHttp || absolute.Scheme == Uri.UriSchemeHttps))
            return baseAddress.IsBaseOf(absolute) ? absolute : null;

        // La API almacena /uploads/... sin el PathBase de IIS.
        var relative = path.TrimStart('/');
        var prefix = baseAddress.AbsolutePath.Trim('/');
        if (prefix.Length > 0 && relative.StartsWith(prefix + "/", StringComparison.OrdinalIgnoreCase))
            relative = relative[(prefix.Length + 1)..];

        if (!Uri.TryCreate(baseAddress, relative, out var resolved) ||
            !baseAddress.IsBaseOf(resolved) ||
            !resolved.AbsolutePath.StartsWith(baseAddress.AbsolutePath + "uploads/", StringComparison.Ordinal))
            return null;

        return resolved;
    }
}
