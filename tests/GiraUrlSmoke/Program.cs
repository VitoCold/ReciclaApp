using ReciclaApp.Services;

var e2e = new Uri("https://example.org/GiraApi/");
var dev = new Uri("http://10.0.2.2:5298/");
var expected = e2e + "uploads/registros/foto.jpg";
Check(e2e, "/uploads/registros/foto.jpg", expected);
Check(e2e, "uploads/registros/foto.jpg", expected);
Check(e2e, "/GiraApi/uploads/registros/foto.jpg", expected);
Check(e2e, expected, expected);
Check(dev, "/uploads/registros/foto.jpg", dev + "uploads/registros/foto.jpg");
Check(e2e, "https://other.example/uploads/foto.jpg", null);
Check(e2e, "http://example.org/GiraApi/uploads/foto.jpg", null);
Check(e2e, "//other.example/uploads/foto.jpg", null);
Check(e2e, "/uploads/../../foto.jpg", null);
Check(e2e, "/uploads/%252e%252e/foto.jpg", null);
Check(e2e, "/uploads/..%2f..%2ffoto.jpg", null);
Check(e2e, "/api/auth/login", null);
Check(e2e, null, null);
Console.WriteLine("OK: 13 comprobaciones de rutas.");

static void Check(Uri root, string? value, string? expected)
{
    var actual = EvidenceUrl.Resolve(value, root)?.AbsoluteUri;
    if (actual != expected)
        throw new InvalidOperationException($"Ruta {value}: esperado {expected}, obtenido {actual}");
}
