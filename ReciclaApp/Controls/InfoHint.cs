using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace ReciclaApp.Controls;

/// <summary>Ayuda contextual bajo demanda. No sustituye alertas de validación.</summary>
public sealed class InfoHint : ContentView
{
    private readonly Button _button;
    private bool _showing;
    private string _caption = "Información";
    private bool _iconOnly;

    public InfoHint()
    {
        HorizontalOptions = LayoutOptions.Start;
        VerticalOptions = LayoutOptions.Center;
        _button = new Button
        {
            Text = "Información",
            ImageSource = "gira_info.png",
            FontSize = 13,
            TextColor = Color.FromArgb("#0753B7"),
            BackgroundColor = Colors.Transparent,
            BorderWidth = 0,
            Padding = new Thickness(6, 0),
            MinimumHeightRequest = 48,
            MinimumWidthRequest = 48,
            HorizontalOptions = LayoutOptions.Start,
            VerticalOptions = LayoutOptions.Center
        };
        SemanticProperties.SetDescription(_button, "Información. Mostrar explicación.");
        _button.Clicked += OnClicked;
        Content = _button;
    }

    public string Text { get; set; } = string.Empty;

    public string Caption
    {
        get => _caption;
        set
        {
            _caption = value;
            UpdateAppearance();
        }
    }

    public bool IconOnly
    {
        get => _iconOnly;
        set
        {
            _iconOnly = value;
            UpdateAppearance();
        }
    }

    private void UpdateAppearance()
    {
        _button.Text = IconOnly ? string.Empty : Caption;
        _button.WidthRequest = IconOnly ? 48 : -1;
        SemanticProperties.SetDescription(_button, Caption + ". Mostrar explicación.");
    }

    private async void OnClicked(object? sender, EventArgs e)
    {
        if (_showing || string.IsNullOrWhiteSpace(Text))
            return;

        Page? page = null;
        for (Element? element = this; element is not null; element = element.Parent)
        {
            if (element is Page owner)
            {
                page = owner;
                break;
            }
        }
        if (page is null)
            return;

        _showing = true;
        try
        {
            await page.DisplayAlert(Caption, Text, "Entendido");
        }
        finally
        {
            _showing = false;
        }
    }
}
