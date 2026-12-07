namespace MauiApp1.Pages;

public partial class ConfiguracoesPage : ContentPage
{
    public ConfiguracoesPage()
    {
        InitializeComponent();

        // Estado inicial = tema atual do dispositivo; só depois ligamos o evento.
        ModoEscuroSwitch.IsToggled = Application.Current?.RequestedTheme == AppTheme.Dark;
        ModoEscuroSwitch.Toggled += OnModoEscuroToggled;
    }

    private void OnModoEscuroToggled(object? sender, ToggledEventArgs e)
    {
        if (Application.Current is { } app)
        {
            app.UserAppTheme = e.Value ? AppTheme.Dark : AppTheme.Light;
        }
    }
}
