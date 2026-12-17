using Microsoft.Extensions.Logging;
using Recicla.Shared.Services;
using ReciclaApp.Services;

namespace ReciclaApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            var apiSettings = GiraApiSettings.Load();
            builder.Services.AddSingleton(apiSettings);
            builder.Services.AddSingleton<Offline.OfflineStoreFactory>();
            builder.Services.AddSingleton<Offline.OfflineCatalogService>();
            builder.Services.AddSingleton(new HttpClient
            {
                BaseAddress = apiSettings.BaseAddress,
                Timeout = TimeSpan.FromSeconds(30)
            });
            builder.Services.AddSingleton<IReciclaApiClient, ReciclaApiClient>();
            builder.Services.AddSingleton<IControlGeneracionWorkflowClient, ControlGeneracionWorkflowClient>();
            builder.Services.AddSingleton<IInventarioApiClient, InventarioApiClient>();
            builder.Services.AddSingleton<IRetiroApiClient, RetiroApiClient>();
            builder.Services.AddSingleton<IDisposicionFinalApiClient, DisposicionFinalApiClient>();
            builder.Services.AddSingleton<IReporteApiClient, ReporteApiClient>();
            builder.Services.AddSingleton<IMonitoreoApiClient, MonitoreoApiClient>();
            builder.Services.AddSingleton<IAuthSessionService, AuthSessionService>();
            builder.Services.AddSingleton<IAdministracionUsuarioApiClient, AdministracionUsuarioApiClient>();
            builder.Services.AddSingleton<IAdministracionSedeApiClient, AdministracionSedeApiClient>();
            builder.Services.AddSingleton<IAdministracionPuntoResiduoApiClient, AdministracionPuntoResiduoApiClient>();
            builder.Services.AddSingleton<IAdministracionProyectoActividadApiClient, AdministracionProyectoActividadApiClient>();
            builder.Services.AddSingleton<IAdministracionResiduoApiClient, AdministracionResiduoApiClient>();
            builder.Services.AddSingleton<IAdministracionEmpresaApiClient, AdministracionEmpresaApiClient>();
            builder.Services.AddSingleton<IRegistroResiduoEvidenciaApiClient, RegistroResiduoEvidenciaApiClient>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            var app = builder.Build();
            AppServices.Initialize(app.Services);
            return app;
        }
    }
}
