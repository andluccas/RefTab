using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using RefTab.Models;

namespace RefTab.Controls
{
    /// <summary>
    /// Renderiza um <see cref="RefTable"/> como um cartão com título, cabeçalhos (agrupados ou não),
    /// linhas com realce ao passar o mouse e notas de rodapé.
    /// </summary>
    public sealed class RefTableView : ContentControl
    {
        public static readonly DependencyProperty TableProperty = DependencyProperty.Register(
            nameof(Table), typeof(RefTable), typeof(RefTableView),
            new PropertyMetadata(null, (d, _) => ((RefTableView)d).Rebuild()));

        public RefTable? Table
        {
            get => (RefTable?)GetValue(TableProperty);
            set => SetValue(TableProperty, value);
        }

        private static readonly FontFamily Mono = new("Consolas");
        private static readonly Brush TextBrush = Freeze("#C8D8E8");
        private static readonly Brush MutedBrush = Freeze("#7A8BA3");
        private static readonly Brush RowBrush = Freeze("#141820");
        private static readonly Brush AltRowBrush = Freeze("#1A2030");
        private static readonly Brush HoverBrush = Freeze("#253045");
        private static readonly Brush HighlightBrush = Freeze("#1F3A5C");
        private static readonly Brush LineBrush = Freeze("#1E2A38");

        private static (Brush Accent, Brush Header, Brush Border, Brush Section) Palette(Accent accent) => accent switch
        {
            Accent.Amber => (Freeze("#E0922E"), Freeze("#3A2000"), Freeze("#5A3500"), Freeze("#2A1A08")),
            Accent.Teal => (Freeze("#3BCCC0"), Freeze("#0A2A2A"), Freeze("#0F3D3D"), Freeze("#0C2020")),
            Accent.Violet => (Freeze("#A07AEA"), Freeze("#1F1038"), Freeze("#33195A"), Freeze("#1A1030")),
            Accent.Rose => (Freeze("#F06A8A"), Freeze("#3A0D1C"), Freeze("#5A1A2E"), Freeze("#2A0F18")),
            Accent.Green => (Freeze("#5CCB6E"), Freeze("#0D2A14"), Freeze("#1A4524"), Freeze("#0F2014")),
            _ => (Freeze("#4A7CF8"), Freeze("#0D1B6E"), Freeze("#1A2A7A"), Freeze("#111A45"))
        };

        private void Rebuild()
        {
            var table = Table;
            if (table is null)
            {
                Content = null;
                return;
            }

            var (accent, header, border, section) = Palette(table.Accent);
            var root = new StackPanel { Margin = new Thickness(0, 6, 0, 8) };

            // Title line
            var titleGrid = new Grid { Margin = new Thickness(0, 0, 0, 4) };
            titleGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            titleGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            titleGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var bar = new Border { Width = 3, CornerRadius = new CornerRadius(2), Background = accent, Margin = new Thickness(0, 1, 8, 1) };
            var title = new TextBlock
            {
                Text = table.Title.ToUpperInvariant(),
                Foreground = Brushes.White,
                FontFamily = Mono,
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                TextWrapping = TextWrapping.Wrap,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(title, 1);
            titleGrid.Children.Add(bar);
            titleGrid.Children.Add(title);
            if (!string.IsNullOrEmpty(table.Reference))
            {
                var reference = new TextBlock
                {
                    Text = table.Reference,
                    Foreground = MutedBrush,
                    FontFamily = Mono,
                    FontSize = 10,
                    Margin = new Thickness(8, 0, 0, 0),
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetColumn(reference, 2);
                titleGrid.Children.Add(reference);
            }

            root.Children.Add(titleGrid);

            // Card
            var rows = new StackPanel();
            var columnCount = table.Columns.Count;
            var widths = table.Widths ?? Enumerable.Repeat(1.0, columnCount).ToArray();

            if (table.Groups is { Count: > 0 })
            {
                var groupCells = new List<(string, int)>();
                foreach (var g in table.Groups)
                {
                    groupCells.Add((g.Text, g.Span));
                }

                rows.Children.Add(BuildRow(groupCells, widths, header, border, isHeader: true, table.LeftAligned));
            }

            rows.Children.Add(BuildRow(table.Columns.Select(c => (c, 1)).ToList(), widths, header, border, isHeader: true, table.LeftAligned));

            var index = 0;
            foreach (var row in table.Rows)
            {
                if (row.IsSection)
                {
                    rows.Children.Add(BuildSection(row.Cells[0], section, accent));
                    index = 0;
                    continue;
                }

                var background = row.IsHighlight ? HighlightBrush : index % 2 == 0 ? RowBrush : AltRowBrush;
                rows.Children.Add(BuildRow(row.Cells.Select(c => (c, 1)).ToList(), widths, background, LineBrush, isHeader: false, table.LeftAligned));
                index++;
            }

            var card = new Border
            {
                BorderBrush = border,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(6),
                ClipToBounds = true,
                Child = rows
            };
            root.Children.Add(card);

            if (!string.IsNullOrEmpty(table.Notes))
            {
                root.Children.Add(new TextBlock
                {
                    Text = table.Notes,
                    Foreground = MutedBrush,
                    FontFamily = Mono,
                    FontSize = 10.5,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(2, 4, 2, 0)
                });
            }

            Content = root;
        }

        private static Border BuildSection(string text, Brush background, Brush accent)
        {
            return new Border
            {
                Background = background,
                Padding = new Thickness(8, 4, 8, 4),
                Child = new TextBlock
                {
                    Text = text,
                    Foreground = accent,
                    FontFamily = Mono,
                    FontSize = 11.5,
                    FontWeight = FontWeights.Bold,
                    TextWrapping = TextWrapping.Wrap
                }
            };
        }

        private static Border BuildRow(
            IReadOnlyList<(string Text, int Span)> cells,
            IReadOnlyList<double> widths,
            Brush background,
            Brush line,
            bool isHeader,
            bool leftAligned)
        {
            var grid = new Grid();
            foreach (var w in widths)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(w, GridUnitType.Star) });
            }

            var column = 0;
            for (var i = 0; i < cells.Count && column < widths.Count; i++)
            {
                var (text, span) = cells[i];
                span = Math.Max(1, Math.Min(span, widths.Count - column));
                var isLast = column + span >= widths.Count;
                var alignLeft = leftAligned && !isHeader;

                var cell = new Border
                {
                    BorderBrush = line,
                    BorderThickness = new Thickness(0, 0, isLast ? 0 : 1, 0),
                    Padding = new Thickness(6, isHeader ? 5 : 4, 6, isHeader ? 5 : 4),
                    Child = new TextBlock
                    {
                        Text = text,
                        Foreground = isHeader ? Brushes.White : column == 0 ? Brushes.White : TextBrush,
                        FontFamily = Mono,
                        FontSize = 12,
                        FontWeight = isHeader || column == 0 ? FontWeights.SemiBold : FontWeights.Normal,
                        TextWrapping = TextWrapping.Wrap,
                        TextAlignment = alignLeft ? TextAlignment.Left : TextAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    }
                };
                Grid.SetColumn(cell, column);
                Grid.SetColumnSpan(cell, span);
                grid.Children.Add(cell);
                column += span;
            }

            var rowBorder = new Border
            {
                Background = background,
                BorderBrush = line,
                BorderThickness = new Thickness(0, 0, 0, 1),
                Child = grid
            };

            if (!isHeader)
            {
                rowBorder.MouseEnter += (_, _) => rowBorder.Background = HoverBrush;
                rowBorder.MouseLeave += (_, _) => rowBorder.Background = background;
            }

            return rowBorder;
        }

        private static Brush Freeze(string hex)
        {
            var brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;
            brush.Freeze();
            return brush;
        }
    }
}
