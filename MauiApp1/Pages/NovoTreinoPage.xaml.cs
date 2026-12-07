using System.Globalization;

namespace MauiApp1.Pages;

public partial class NovoTreinoPage : ContentPage
{
    public NovoTreinoPage()
    {
        InitializeComponent();
    }

    private async void OnSalvarClicked(object? sender, EventArgs e)
    {
        var duracaoValida = int.TryParse(DuracaoEntry.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var minutos) && minutos > 0;

        if (string.IsNullOrWhiteSpace(NomeEntry.Text) || !duracaoValida)
        {
            await DisplayAlertAsync("Atenção", "Informe o nome do treino e uma duração válida (em minutos).", "OK");
            return;
        }

        // Projeto de demonstração: não há banco de dados, então só confirmamos o cadastro.
        await DisplayAlertAsync(
            "Treino salvo!",
            $"{SituacaoPicker.SelectedItem}: {NomeEntry.Text} · {GrupoPicker.SelectedItem} · {minutos} min.\n(Demonstração: os dados não são gravados.)",
            "OK");

        await Shell.Current.GoToAsync(".."); // volta para a página anterior
    }
}
