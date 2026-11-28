namespace ReciclaApp;

public static class GiraEnvironment
{
#if GIRA_DEV
    public const string Name = "DEV";
#if ANDROID
    private const string BaseUrl = "http://10.0.2.2:5298/";
#else
    private const string BaseUrl = "http://localhost:5298/";
#endif
#elif GIRA_E2E
    public const string Name = "E2E";
    private const string BaseUrl = "https://cersys.contugas.com.pe:8444/GiraApi/";
#else
#error Ambiente GIRA no habilitado.
#endif

    public static string DisplayLabel => $"GIRA {Name}";
    public static Uri ApiBaseAddress { get; } = new(BaseUrl, UriKind.Absolute);
}
