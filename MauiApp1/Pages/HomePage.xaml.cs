namespace MauiApp1.Pages;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Chamado ao tocar em qualquer card (ou no "Ver todas").
    /// O destino vem do CommandParameter do TapGestureRecognizer (propriedade Rota do atalho).
    /// </summary>
    private async void OnAtalhoTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is string rota && !string.IsNullOrWhiteSpace(rota))
        {
            await Shell.Current.GoToAsync(rota);
        }
    }
}
