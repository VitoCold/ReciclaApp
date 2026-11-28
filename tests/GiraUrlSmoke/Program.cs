using Recicla.Shared.Services;

var e2e = new Uri("https://cersys.contugas.com.pe:8444/GiraApi/");
var dev = new Uri("http://10.0.2.2:5298/");
var expected = e2e + "uploads/registros/foto.jpg";

Check(new Uri(e2e, "api/auth/login").AbsoluteUri, e2e + "api/auth/login");
Check(ApiUrlResolver.ResolveEvidence(e2e, "/uploads/registros/foto.jpg")?.AbsoluteUri, expected);
Check(ApiUrlResolver.ResolveEvidence(e2e, "uploads/registros/foto.jpg")?.AbsoluteUri, expected);
Check(ApiUrlResolver.ResolveEvidence(e2e, "/GiraApi/uploads/registros/foto.jpg")?.AbsoluteUri, expected);
Check(ApiUrlResolver.ResolveEvidence(e2e, expected)?.AbsoluteUri, expected);
Check(ApiUrlResolver.ResolveEvidence(dev, "/uploads/registros/foto.jpg")?.AbsoluteUri, dev + "uploads/registros/foto.jpg");
Check(ApiUrlResolver.ResolveEvidence(e2e, "https://example.org/uploads/foto.jpg")?.AbsoluteUri, null);
Check(ApiUrlResolver.ResolveEvidence(e2e, "//example.org/uploads/foto.jpg")?.AbsoluteUri, null);
Check(ApiUrlResolver.ResolveEvidence(e2e, "/uploads/../../foto.jpg")?.AbsoluteUri, null);
Check(ApiUrlResolver.ResolveEvidence(e2e, null)?.AbsoluteUri, null);
Console.WriteLine("OK: 10 comprobaciones de rutas.");

static void Check(string? actual, string? expected)
{
    if (!string.Equals(actual, expected, StringComparison.Ordinal))
        throw new InvalidOperationException($"Esperado: {expected ?? "(null)"}; obtenido: {actual ?? "(null)"}");
}
