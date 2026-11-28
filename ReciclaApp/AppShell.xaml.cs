using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ReciclaApp.Navigation;
using ReciclaApp.Pages;
using ReciclaApp.Services;

namespace ReciclaApp
{
    public partial class AppShell : Shell
    {
        private static readonly string[] RutasPrincipales =
        {
            "controles-generacion",
            "stock-residuos",
            "retiros",
            "reportes",
            "monitoreo",
            "administracion",
            "perfil"
        };

        private bool _sessionChecked;
        private bool _checkingProtectedRoute;

        public AppShell()
        {
            InitializeComponent();
            AppNameLabel.Text = GiraEnvironment.Name == "PRD" ? "GIRA" : $"GIRA {GiraEnvironment.Name}";
            AppEnvironmentLabel.Text = GiraEnvironment.Name == "PRD" ? "Gestión de residuos" : GiraEnvironment.DisplayName;
            RegistrarRutas();
            Loaded += OnShellLoaded;
            Navigated += OnShellNavigated;
        }

        private async void OnShellLoaded(object? sender, EventArgs e)
        {
            if (_sessionChecked)
                return;

            _sessionChecked = true;
            var services = AppServices.Services;

            try
            {
                var session = services.GetRequiredService<IAuthSessionService>();
                if (await session.RestoreSessionAsync())
                {
                    ActualizarVisibilidadPorRol(session.CurrentUser);
                    await AppNavigator.IrAControlesGeneracionAsync();
                }
            }
            catch (Exception ex)
            {
                services.GetService<ILogger<AppShell>>()?
                    .LogWarning(ex, "No se pudo restaurar la sesión al iniciar la aplicación.");
            }
        }

        private async void OnShellNavigated(object? sender, ShellNavigatedEventArgs e)
        {
            var location = e.Current.Location.OriginalString;
            var isLogin = EsRuta(location, "login");
            var esPrincipal = EsRutaPrincipal(location);

            FlyoutIsPresented = false;
            FlyoutBehavior = !isLogin && esPrincipal
                ? Microsoft.Maui.FlyoutBehavior.Flyout
                : Microsoft.Maui.FlyoutBehavior.Disabled;

            if (isLogin || _checkingProtectedRoute)
                return;

            var services = AppServices.Services;
            var session = services.GetRequiredService<IAuthSessionService>();
            if (session.IsAuthenticated)
            {
                ActualizarVisibilidadPorRol(session.CurrentUser);
                return;
            }

            _checkingProtectedRoute = true;
            try
            {
                if (!await session.RestoreSessionAsync())
                {
                    await AppNavigator.IrAlLoginAsync();
                }
                else
                {
                    ActualizarVisibilidadPorRol(session.CurrentUser);
                }
            }
            finally
            {
                _checkingProtectedRoute = false;
            }
        }

        private void ActualizarVisibilidadPorRol(Recicla.Shared.Contracts.UsuarioDto? usuario)
        {
            var puedeGestionarSalidaYReportes = usuario is not null &&
                (usuario.Roles.Contains("ADMINISTRADOR") ||
                 usuario.Roles.Contains("AMBIENTAL") ||
                 usuario.Roles.Contains("RESPONSABLE_OPERATIVO"));

            Shell.SetFlyoutItemIsVisible(RetirosShellContent, puedeGestionarSalidaYReportes);
            Shell.SetFlyoutItemIsVisible(ReportesShellContent, puedeGestionarSalidaYReportes);

            var puedeMonitorear = usuario is not null &&
                (usuario.Roles.Contains("ADMINISTRADOR") ||
                 usuario.Roles.Contains("AMBIENTAL"));
            Shell.SetFlyoutItemIsVisible(MonitoreoShellContent, puedeMonitorear);
            Shell.SetFlyoutItemIsVisible(
                AdministracionShellContent,
                usuario?.Roles.Contains("ADMINISTRADOR") == true);
        }

        private static bool EsRutaPrincipal(string? location)
        {
            if (string.IsNullOrWhiteSpace(location))
                return false;

            var normalizada = location.Trim('/');
            return RutasPrincipales.Any(route =>
                string.Equals(normalizada, route, StringComparison.OrdinalIgnoreCase));
        }

        private static bool EsRuta(string? location, string route) =>
            !string.IsNullOrWhiteSpace(location) &&
            string.Equals(location.Trim('/'), route, StringComparison.OrdinalIgnoreCase);

        private static void RegistrarRutas()
        {
            Routing.RegisterRoute(AppRoutes.NuevoControlGeneracion, typeof(NuevoControlGeneracionPage));
            Routing.RegisterRoute(AppRoutes.DetalleControlGeneracion, typeof(ControlGeneracionDetallePage));
            Routing.RegisterRoute(AppRoutes.AsignarUsuarioControl, typeof(AsignarUsuarioControlPage));
            Routing.RegisterRoute(AppRoutes.DetalleRegistroControl, typeof(RegistroControlDetallePage));
            Routing.RegisterRoute(AppRoutes.NuevoRetiro, typeof(NuevoRetiroPage));
            Routing.RegisterRoute(AppRoutes.DetalleRetiro, typeof(RetiroDetallePage));
            Routing.RegisterRoute(AppRoutes.NuevaDisposicionFinal, typeof(NuevaDisposicionFinalPage));
            Routing.RegisterRoute(AppRoutes.TrazabilidadResiduo, typeof(TrazabilidadResiduoPage));
            Routing.RegisterRoute(AppRoutes.DetalleRegistro, typeof(DetalleRegistroDetallePage));
            Routing.RegisterRoute(AppRoutes.DetalleResiduoDetalle, typeof(DetalleResiduoDetallePage));
            Routing.RegisterRoute(AppRoutes.DetalleResiduoFotos, typeof(DetalleResiduoFotosPage));
            Routing.RegisterRoute(AppRoutes.RegistrarResiduo, typeof(RegistrarResiduoPage));
            Routing.RegisterRoute(AppRoutes.AdministracionUsuarios, typeof(AdministracionUsuariosPage));
            Routing.RegisterRoute(AppRoutes.EditarAdministracionUsuario, typeof(EditarAdministracionUsuarioPage));
            Routing.RegisterRoute(AppRoutes.AdministracionSedes, typeof(AdministracionSedesPage));
            Routing.RegisterRoute(AppRoutes.EditarAdministracionSede, typeof(EditarAdministracionSedePage));
            Routing.RegisterRoute(AppRoutes.AdministracionPuntosResiduo, typeof(AdministracionPuntosResiduoPage));
            Routing.RegisterRoute(AppRoutes.EditarAdministracionPuntoResiduo, typeof(EditarAdministracionPuntoResiduoPage));
            Routing.RegisterRoute(AppRoutes.AdministracionProyectos, typeof(AdministracionProyectosPage));
            Routing.RegisterRoute(AppRoutes.EditarAdministracionProyecto, typeof(EditarAdministracionProyectoPage));
            Routing.RegisterRoute(AppRoutes.AdministracionActividades, typeof(AdministracionActividadesPage));
            Routing.RegisterRoute(AppRoutes.EditarAdministracionActividad, typeof(EditarAdministracionActividadPage));
            Routing.RegisterRoute(AppRoutes.AdministracionTiposResiduo, typeof(AdministracionTiposResiduoPage));
            Routing.RegisterRoute(AppRoutes.EditarAdministracionTipoResiduo, typeof(EditarAdministracionTipoResiduoPage));
            Routing.RegisterRoute(AppRoutes.AdministracionResiduos, typeof(AdministracionResiduosPage));
            Routing.RegisterRoute(AppRoutes.EditarAdministracionResiduo, typeof(EditarAdministracionResiduoPage));
            Routing.RegisterRoute(AppRoutes.AdministracionEmpresas, typeof(AdministracionEmpresasPage));
            Routing.RegisterRoute(AppRoutes.EditarAdministracionEmpresa, typeof(EditarAdministracionEmpresaPage));
        }
    }
}
