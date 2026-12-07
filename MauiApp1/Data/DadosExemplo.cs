using System.Globalization;
using MauiApp1.Models;

namespace MauiApp1.Data;

/// <summary>
/// Dados fictícios só para ilustrar as telas (não há banco de dados neste projeto).
/// </summary>
public static class DadosExemplo
{
    public static readonly CultureInfo PtBr = new("pt-BR");

    public const int MetaSemanal = 6;

    // Ícones (Material Icons): eb43=fitness_center, e566=directions_run, ea78=self_improvement, e9e4=speed
    public static readonly List<Treino> Todos = new()
    {
        new() { Nome = "Peito e tríceps",   Grupo = "Peito",      DuracaoMin = 55, Calorias = 420, Data = new(2026, 12, 7),  Concluido = true,  Glyph = "\ueb43", Cor = Paleta.Primary },
        new() { Nome = "Corrida leve 5 km", Grupo = "Cardio",     DuracaoMin = 35, Calorias = 380, Data = new(2026, 12, 6),  Concluido = true,  Glyph = "\ue566", Cor = Paleta.Info },
        new() { Nome = "Costas e bíceps",   Grupo = "Costas",     DuracaoMin = 50, Calorias = 360, Data = new(2026, 12, 4),  Concluido = true,  Glyph = "\ueb43", Cor = Paleta.Violet },
        new() { Nome = "Treino de pernas",  Grupo = "Pernas",     DuracaoMin = 60, Calorias = 510, Data = new(2026, 12, 3),  Concluido = true,  Glyph = "\ueb43", Cor = Paleta.Danger },
        new() { Nome = "Yoga e alongamento",Grupo = "Mobilidade", DuracaoMin = 30, Calorias = 120, Data = new(2026, 12, 2),  Concluido = true,  Glyph = "\uea78", Cor = Paleta.Success },
        new() { Nome = "Ombros e abdômen",  Grupo = "Ombros",     DuracaoMin = 45, Calorias = 300, Data = new(2026, 12, 8),  Concluido = false, Glyph = "\ueb43", Cor = Paleta.Warning },
        new() { Nome = "HIIT 25 minutos",   Grupo = "Cardio",     DuracaoMin = 25, Calorias = 330, Data = new(2026, 12, 9),  Concluido = false, Glyph = "\ue9e4", Cor = Paleta.Info },
        new() { Nome = "Pernas e glúteos",  Grupo = "Pernas",     DuracaoMin = 60, Calorias = 500, Data = new(2026, 12, 10), Concluido = false, Glyph = "\ueb43", Cor = Paleta.Danger },
    };

    public static readonly List<Treino> Concluidos = Todos.Where(t => t.Concluido).ToList();
    public static readonly List<Treino> Planejados = Todos.Where(t => !t.Concluido).ToList();
    public static readonly List<Treino> Recentes = Concluidos.Take(3).ToList();

    // ----- Totais (treinos concluídos) -----
    public static int TotalConcluidos => Concluidos.Count;
    public static int TotalMinutos => Concluidos.Sum(t => t.DuracaoMin);
    public static int TotalCalorias => Concluidos.Sum(t => t.Calorias);

    public static string SemanaTexto => $"{TotalConcluidos} de {MetaSemanal}";
    public static double SemanaProgresso => Math.Min(1.0, (double)TotalConcluidos / MetaSemanal);
    public static string MinutosTexto => $"{TotalMinutos} min";
    public static string CaloriasTexto => $"{TotalCalorias.ToString("N0", PtBr)} kcal";

    public static string ResumoTodosTexto => $"{Todos.Count} treinos · {Concluidos.Count} concluídos e {Planejados.Count} planejados";
    public static string ResumoConcluidosTexto => $"{TotalMinutos} min treinados · {CaloriasTexto} queimadas";
    public static string ResumoPlanejadosTexto => $"{Planejados.Count} treinos pela frente · {Planejados.Sum(t => t.DuracaoMin)} min no total";

    // ----- Home: cards clicáveis -----
    public static readonly List<Atalho> Atalhos = new()
    {
        new() { Titulo = "Meus treinos",  Descricao = "Todos, concluídos e planejados", Glyph = "\ueb43", Cor = Paleta.Primary, Rota = "//TreinosPage" },
        new() { Titulo = "Novo treino",   Descricao = "Registrar ou agendar",           Glyph = "\ue147", Cor = Paleta.Success, Rota = "NovoTreinoPage" },
        new() { Titulo = "Metas",         Descricao = "Acompanhe seus objetivos",       Glyph = "\ue153", Cor = Paleta.Warning, Rota = "//MetasPage" },
        new() { Titulo = "Evolução",      Descricao = "Minutos por grupo muscular",     Glyph = "\ue26b", Cor = Paleta.Violet,  Rota = "//RelatoriosPage" },
        new() { Titulo = "Configurações", Descricao = "Tema e preferências",            Glyph = "\ue8b8", Cor = Paleta.Gray,    Rota = "//ConfiguracoesPage" },
        new() { Titulo = "Sobre",         Descricao = "Conheça o projeto",              Glyph = "\ue88e", Cor = Paleta.Info,    Rota = "//SobrePage" },
    };

    // ----- Metas -----
    public static readonly List<Meta> Metas = new()
    {
        new() { Nome = "Correr 50 km no mês",   Atual = 32,  Alvo = 50, Unidade = "km",    Glyph = "\ue566", Cor = Paleta.Info },
        new() { Nome = "Treinar 20 dias",       Atual = 14,  Alvo = 20, Unidade = "dias",  Glyph = "\ue878", Cor = Paleta.Primary },
        new() { Nome = "Perder 3 kg",           Atual = 1.8, Alvo = 3,  Unidade = "kg",    Glyph = "\ue9e4", Cor = Paleta.Success },
        new() { Nome = "Alongar após o treino", Atual = 9,   Alvo = 20, Unidade = "dias",  Glyph = "\uea78", Cor = Paleta.Violet },
    };

    // ----- Evolução: minutos por grupo muscular (treinos concluídos) -----
    public static List<ResumoGrupo> MinutosPorGrupo()
    {
        var cores = new[] { Paleta.Primary, Paleta.Info, Paleta.Violet, Paleta.Success, Paleta.Warning };
        var total = TotalMinutos;

        return Concluidos
            .GroupBy(t => t.Grupo)
            .Select(g => new { Nome = g.Key, Soma = g.Sum(t => t.DuracaoMin) })
            .OrderByDescending(x => x.Soma)
            .Select((x, i) => new ResumoGrupo
            {
                Nome = x.Nome,
                Minutos = x.Soma,
                Percentual = total == 0 ? 0 : (double)x.Soma / total,
                Cor = cores[i % cores.Length],
            })
            .ToList();
    }
}
