namespace ReciclaApp.Services;

internal static class EvidenceUrl
{
    public static Uri? Resolve(string? url, Uri? baseAddress)
    {
        if (string.IsNullOrWhiteSpace(url) || baseAddress is null ||
            !baseAddress.IsAbsoluteUri || baseAddress.Scheme is not ("http" or "https"))
            return null;

        var value = url.Trim();
        if (value.StartsWith("//", StringComparison.Ordinal) || value.Contains('\\'))
            return null;

        var root = new Uri(baseAddress.AbsoluteUri.TrimEnd('/') + "/");
        Uri? result;
        if (Uri.TryCreate(value, UriKind.Absolute, out var absolute) &&
            absolute.Scheme is "http" or "https")
        {
            result = absolute;
        }
        else
        {
            var relative = value.TrimStart('/');
            var prefix = root.AbsolutePath.Trim('/');
            if (prefix.Length > 0 && relative.StartsWith(prefix + "/", StringComparison.OrdinalIgnoreCase))
                relative = relative[(prefix.Length + 1)..];
            if (!Uri.TryCreate(root, relative, out result))
                return null;
        }

        if (result.Scheme != root.Scheme || result.Host != root.Host ||
            result.Port != root.Port || !string.IsNullOrEmpty(result.UserInfo) ||
            !root.IsBaseOf(result) ||
            !result.AbsolutePath.StartsWith(root.AbsolutePath + "uploads/", StringComparison.Ordinal))
            return null;

        var decoded = Uri.UnescapeDataString(result.AbsolutePath);
        if (decoded.Contains('\\') || decoded.Contains('%') ||
            decoded.Split('/').Any(segment => segment is "." or ".."))
            return null;

        return result;
    }
}
