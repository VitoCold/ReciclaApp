using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ReciclaApp.Navigation;
using ReciclaApp.Services;

namespace ReciclaApp.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
        var settings = AppServices.Services.GetRequiredService<GiraApiSettings>();
        AmbienteLabel.Text = $"Ambiente {settings.EnvironmentName}";
        AmbienteLabel.IsVisible = settings.EnvironmentName != "PRD";
    }

    // El contenedor XAML define el borde; Android no debe dibujar otro subrayado.
    private void OnLoginEntryHandlerChanged(object? sender, EventArgs e)
    {
#if ANDROID
        if (sender is Entry entry && entry.Handler?.PlatformView is Android.Widget.EditText nativeEntry)
        {
            nativeEntry.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(
                Android.Graphics.Color.Transparent);
        }
#endif
    }

    private async void OnLoginClicked(object sender, EventArgs e) => await LoginAsync();

    private async void OnPasswordCompleted(object sender, EventArgs e) => await LoginAsync();

    private void OnTogglePasswordClicked(object sender, EventArgs e)
    {
        ClaveEntry.IsPassword = !ClaveEntry.IsPassword;
        ActualizarVisibilidadClave();
    }

    private void ActualizarVisibilidadClave()
    {
        TogglePasswordButton.Source = ClaveEntry.IsPassword ? "gira_eye.png" : "gira_eyeoff.png";
        SemanticProperties.SetDescription(TogglePasswordButton,
            ClaveEntry.IsPassword ? "Mostrar contraseña" : "Ocultar contraseña");
    }

    private async Task LoginAsync()
    {
        if (!LoginButton.IsEnabled)
            return;

        var usuario = UsuarioEntry.Text?.Trim();
        var clave = ClaveEntry.Text;

        if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))
        {
            ShowError("Ingresa tu usuario y clave.");
            return;
        }

        SetBusy(true);
        ErrorLabel.IsVisible = false;

        var services = AppServices.Services;

        try
        {
            var session = services.GetRequiredService<IAuthSessionService>();
            var logger = services.GetRequiredService<ILogger<LoginPage>>();

            var response = await session.LoginAsync(usuario, clave);

            logger.LogInformation("Sesión iniciada para {UsuarioId}", response.Usuario.UsuarioId);
            ClaveEntry.Text = string.Empty;
            ClaveEntry.IsPassword = true;
            ActualizarVisibilidadClave();

            await AppNavigator.IrAControlesGeneracionAsync();
        }
        catch (HttpRequestException)
        {
            ShowError("No se pudo iniciar sesión. Verifica tus credenciales y que la API esté disponible.");
        }
        catch (Exception ex)
        {
            services.GetService<ILogger<LoginPage>>()?.LogError(ex, "Error iniciando sesión.");
            ShowError("Ocurrió un error al iniciar sesión.");
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        LoginButton.IsEnabled = !busy;
        UsuarioEntry.IsEnabled = !busy;
        ClaveEntry.IsEnabled = !busy;
        TogglePasswordButton.IsEnabled = !busy;
        LoginActivity.IsVisible = busy;
        LoginActivity.IsRunning = busy;
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }
}
