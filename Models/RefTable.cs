namespace RefTab.Models
{
    /// <summary>Paleta de cores de destaque usada nos cabeçalhos das tabelas.</summary>
    public enum Accent
    {
        Blue,
        Amber,
        Teal,
        Violet,
        Rose,
        Green
    }

    /// <summary>Célula de cabeçalho agrupado (ocupa várias colunas).</summary>
    public sealed record HeaderGroup(string Text, int Span);

    /// <summary>Linha de tabela. Linhas de seção ocupam a largura toda.</summary>
    public sealed record RefRow(IReadOnlyList<string> Cells, bool IsSection = false, bool IsHighlight = false)
    {
        public static RefRow Of(params string[] cells) => new(cells);
        public static RefRow Section(string text) => new(new[] { text }, IsSection: true);
        public static RefRow Highlight(params string[] cells) => new(cells, IsHighlight: true);
    }

    /// <summary>Tabela de referência genérica, renderizada por Controls.RefTableView.</summary>
    public sealed class RefTable
    {
        public required string Title { get; init; }

        /// <summary>Item da norma de origem (ex.: "NBR 6118:2026 – Tabela 7.2").</summary>
        public string? Reference { get; init; }

        public Accent Accent { get; init; } = Accent.Blue;

        public IReadOnlyList<HeaderGroup>? Groups { get; init; }

        public required IReadOnlyList<string> Columns { get; init; }

        /// <summary>Pesos relativos de largura das colunas (padrão: todas iguais).</summary>
        public IReadOnlyList<double>? Widths { get; init; }

        public required IReadOnlyList<RefRow> Rows { get; init; }

        public string? Notes { get; init; }

        /// <summary>Termos extras para a busca global (não aparecem na tela).</summary>
        public string? Keywords { get; init; }

        /// <summary>Alinha o texto das células à esquerda (útil para tabelas descritivas).</summary>
        public bool LeftAligned { get; init; }
    }
}

namespace RefTab.Models
{
    /// <summary>Resultado em destaque (número grande) exibido nas calculadoras.</summary>
    public sealed record Kpi(string Label, string Value, string Unit, string Detail, Accent Accent = Accent.Amber)
    {
        public string AccentHex => Accent switch
        {
            Accent.Amber => "#B86E00",
            Accent.Teal => "#16857D",
            Accent.Violet => "#6B4FBF",
            Accent.Rose => "#B83A62",
            Accent.Green => "#2B8443",
            _ => "#2E75B6"
        };
    }
}
