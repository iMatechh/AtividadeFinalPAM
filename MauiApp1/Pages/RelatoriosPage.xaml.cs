using MauiApp1.Data;

namespace MauiApp1.Pages;

public partial class RelatoriosPage : ContentPage
{
    public RelatoriosPage()
    {
        InitializeComponent();
        BindableLayout.SetItemsSource(GruposLayout, DadosExemplo.MinutosPorGrupo());
    }
}
