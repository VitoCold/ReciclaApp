using System.Collections.ObjectModel;
using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Recicla.Shared.Contracts;
using Recicla.Shared.Services;
using ReciclaApp.Navigation;
using ReciclaApp.Services;

namespace ReciclaApp.Pages;

public partial class ControlesGeneracionPage : ContentPage
{
    private readonly ObservableCollection<ControlGeneracionListItemDto> _controles = new();
    private IReadOnlyCollection<ControlGeneracionListItemDto> _todos = Array.Empty<ControlGeneracionListItemDto>();
    private bool _isLoading;
    private bool _loaded;
    private Guid? _usuarioActualId;
    private string _emptyHint = "Cuando tengas un control asignado aparecerá aquí.";

    private sealed record FiltroEstado(string Codigo, string Nombre);

    public ControlesGeneracionPage()
    {
        InitializeComponent();
        ControlesCollectionView.ItemsSource = _controles;
        EstadoPicker.ItemsSource = new List<FiltroEstado> { new("", "Todos los estados") };
        EstadoPicker.SelectedIndex = 0;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var session = AppServices.Services.GetRequiredService<IAuthSessionService>();
        if (!session.IsAuthenticated && !await session.RestoreSessionAsync())
        {
            await AppNavigator.IrAlLoginAsync();
            return;
        }

        ConfigurarExperiencia(session.CurrentUser);
        await CargarControlesAsync(!_loaded);
    }

    private void ConfigurarExperiencia(UsuarioDto? usuario)
    {
        if (usuario is null)
            return;

        if (_usuarioActualId != usuario.UsuarioId)
        {
            _usuarioActualId = usuario.UsuarioId;
            _loaded = false;
            _todos = Array.Empty<ControlGeneracionListItemDto>();
            BuscarControl.Text = string.Empty;
            ActualizarFiltros();
            AplicarFiltros();
        }

        UsuarioHeaderLabel.Text = string.Join(" ", new[] { usuario.Nombres, usuario.Apellidos }
            .Where(x => !string.IsNullOrWhiteSpace(x)));

        var esAmbiental = usuario.Roles.Contains("AMBIENTAL");
        var esAdministrador = usuario.Roles.Contains("ADMINISTRADOR");
        var esResponsable = usuario.Roles.Contains("RESPONSABLE_OPERATIVO");
        var accesoGlobal = esAmbiental || esAdministrador;

        TituloLabel.Text = accesoGlobal ? "Todos los controles" : "Mis controles";
        SubtituloLabel.Text = esAmbiental
            ? "Supervisión global de los controles de generación"
            : esAdministrador
                ? "Consulta global de los controles de generación"
                : "Controles creados por ti o con una asignación vigente";
        NuevoControlButton.IsVisible = esResponsable;
        _emptyHint = esResponsable
            ? "Crea un control, completa el equipo y envíalo a revisión Ambiental."
            : accesoGlobal
                ? "Los controles creados por los responsables aparecerán aquí."
                : "Cuando te asignen a un control aparecerá aquí.";
        AplicarFiltros();
    }

    private async Task CargarControlesAsync(bool showLoader)
    {
        if (_isLoading)
            return;

        _isLoading = true;
        ErrorBorder.IsVisible = false;
        if (showLoader)
        {
            ActivityIndicator.IsVisible = true;
            ActivityIndicator.IsRunning = true;
        }

        try
        {
            var apiClient = AppServices.Services.GetRequiredService<IReciclaApiClient>();
            var controles = await apiClient.ListarControlesGeneracionAsync();

            _todos = controles;
            _loaded = true;
            ActualizarFiltros();
            AplicarFiltros();
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            var session = AppServices.Services.GetRequiredService<IAuthSessionService>();
            await session.LogoutAsync();
            await AppNavigator.IrAlLoginAsync();
        }
        catch (Exception ex)
        {
            AppServices.Services.GetService<ILogger<ControlesGeneracionPage>>()?
                .LogError(ex, "Error cargando controles de generación.");
            ErrorLabel.Text = "No se pudieron cargar los controles. Verifica la API e inténtalo nuevamente.";
            ErrorBorder.IsVisible = true;
        }
        finally
        {
            _isLoading = false;
            ControlesRefreshView.IsRefreshing = false;
            ActivityIndicator.IsRunning = false;
            ActivityIndicator.IsVisible = false;
        }
    }

    // Solo filtra los controles devueltos por la API para el usuario actual.
    private void ActualizarFiltros()
    {
        var codigo = (EstadoPicker.SelectedItem as FiltroEstado)?.Codigo ?? "";
        var opciones = new List<FiltroEstado> { new("", "Todos los estados") };
        opciones.AddRange(_todos.GroupBy(x => x.EstadoCodigo)
            .Select(g => new FiltroEstado(g.Key, g.First().Estado))
            .OrderBy(x => x.Nombre));
        EstadoPicker.ItemsSource = opciones;
        EstadoPicker.SelectedIndex = Math.Max(0, opciones.FindIndex(x => x.Codigo == codigo));
    }

    private void AplicarFiltros()
    {
        if (ControlesCollectionView is null || BuscarControl is null || EstadoPicker is null || CantidadLabel is null || EmptyControlsView is null || EmptyTitleLabel is null || EmptyHintLabel is null)
            return;

        var texto = BuscarControl.Text?.Trim() ?? "";
        var estado = (EstadoPicker.SelectedItem as FiltroEstado)?.Codigo ?? "";
        var resultados = _todos.Where(x =>
            (estado.Length == 0 || x.EstadoCodigo == estado) &&
            (texto.Length == 0 || new[] { x.Codigo, x.Sede, x.EmpresaResponsable, x.Proyecto, x.Actividad }
                .Any(v => v?.Contains(texto, StringComparison.CurrentCultureIgnoreCase) == true))).ToList();

        _controles.Clear();
        foreach (var item in resultados)
            _controles.Add(item);

        CantidadLabel.Text = $"{resultados.Count} de {_todos.Count} controles";
        var filtrado = _todos.Count > 0 && resultados.Count == 0;
        EmptyTitleLabel.Text = filtrado ? "Sin resultados" : "No hay controles disponibles";
        EmptyHintLabel.Text = filtrado ? "Prueba otro texto o selecciona otro estado." : _emptyHint;
        EmptyControlsView.IsVisible = _loaded && resultados.Count == 0;
    }

    private void OnBuscarChanged(object sender, TextChangedEventArgs e) => AplicarFiltros();

    private void OnEstadoChanged(object sender, EventArgs e) => AplicarFiltros();

    private void OnMenuTapped(object sender, TappedEventArgs e) => Shell.Current.FlyoutIsPresented = true;

    private async void OnPerfilTapped(object sender, TappedEventArgs e) => await AppNavigator.IrAPerfilAsync();

    private async void OnNuevoControlClicked(object sender, EventArgs e) => await AppNavigator.IrANuevoControlGeneracionAsync();

    private async void OnControlTapped(object sender, TappedEventArgs e)
    {
        if (Guid.TryParse(e.Parameter?.ToString(), out var controlId))
            await AppNavigator.IrADetalleControlGeneracionAsync(controlId);
    }

    private async void OnRefreshRequested(object sender, EventArgs e) => await CargarControlesAsync(false);

    private async void OnReintentarTapped(object sender, TappedEventArgs e) => await CargarControlesAsync(!_loaded);
}
