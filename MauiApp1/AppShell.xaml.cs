using MauiApp1.Pages;

namespace MauiApp1
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Páginas que NÃO estão no menu: são empilhadas (push) a partir de outras telas.
            Routing.RegisterRoute(nameof(NovoTreinoPage), typeof(NovoTreinoPage));
        }

        // Toque no rodapé do menu lateral: fecha o menu e abre "Sobre".
        private async void OnFooterTapped(object? sender, TappedEventArgs e)
        {
            FlyoutIsPresented = false;
            await GoToAsync("//SobrePage");
        }
    }
}
