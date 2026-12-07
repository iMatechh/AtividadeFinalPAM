namespace MauiApp1.Pages;

public partial class SobrePage : ContentPage
{
    public SobrePage()
    {
        InitializeComponent();
        VersaoLabel.Text = $"Versão {AppInfo.Current.VersionString}";
    }

    private async void OnVoltarClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//HomePage");
    }
}
