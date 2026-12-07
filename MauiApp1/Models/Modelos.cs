using Microsoft.Maui.Graphics;
using MauiApp1.Data;

namespace MauiApp1.Models;

/// <summary>Um treino (concluído ou planejado).</summary>
public class Treino
{
    public string Nome { get; init; } = "";
    public string Grupo { get; init; } = "";
    public int DuracaoMin { get; init; }
    public int Calorias { get; init; }
    public DateTime Data { get; init; }
    public bool Concluido { get; init; }

    /// <summary>Código do ícone (fonte Material Icons).</summary>
    public string Glyph { get; init; } = "\ueb43";
    public Color Cor { get; init; } = Paleta.Primary;

    public string Subtitulo => $"{Grupo} · {DuracaoMin} min · {Data.ToString("dd/MM", DadosExemplo.PtBr)}";
    public string DetalheTexto => Concluido ? $"{Calorias} kcal" : "Planejado";
    public Color CorDetalhe => Concluido ? Paleta.Success : Paleta.Warning;
}

/// <summary>Um card clicável da Home.</summary>
public class Atalho
{
    public string Titulo { get; init; } = "";
    public string Descricao { get; init; } = "";
    public string Glyph { get; init; } = "";
    public Color Cor { get; init; } = Paleta.Primary;

    /// <summary>Rota do Shell. "//Nome" troca de seção; "Nome" empilha uma página.</summary>
    public string Rota { get; init; } = "";
}

/// <summary>Uma meta de treino.</summary>
public class Meta
{
    public string Nome { get; init; } = "";
    public double Atual { get; init; }
    public double Alvo { get; init; }
    public string Unidade { get; init; } = "";
    public string Glyph { get; init; } = "\ue153";
    public Color Cor { get; init; } = Paleta.Primary;

    public double Progresso => Alvo == 0 ? 0 : Math.Min(1.0, Atual / Alvo);
    public string ProgressoTexto => Progresso.ToString("P0", DadosExemplo.PtBr);
    public string ValoresTexto => $"{Atual.ToString("0.#", DadosExemplo.PtBr)} de {Alvo.ToString("0.#", DadosExemplo.PtBr)} {Unidade}";
}

/// <summary>Minutos treinados em um grupo muscular (tela de relatórios).</summary>
public class ResumoGrupo
{
    public string Nome { get; init; } = "";
    public int Minutos { get; init; }
    public double Percentual { get; init; }
    public Color Cor { get; init; } = Paleta.Primary;

    public string MinutosTexto => $"{Minutos} min";
    public string PercentualTexto => Percentual.ToString("P0", DadosExemplo.PtBr);
}

/// <summary>Cores usadas no código C# (espelham Resources/Styles/Colors.xaml).</summary>
public static class Paleta
{
    public static readonly Color Primary = Color.FromArgb("#EA580C");
    public static readonly Color Success = Color.FromArgb("#16A34A");
    public static readonly Color Danger = Color.FromArgb("#E11D48");
    public static readonly Color Warning = Color.FromArgb("#F59E0B");
    public static readonly Color Info = Color.FromArgb("#2563EB");
    public static readonly Color Violet = Color.FromArgb("#7C3AED");
    public static readonly Color Gray = Color.FromArgb("#64748B");
}
