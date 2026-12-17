using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using RefTab.Models;

namespace RefTab.Controls
{
    /// <summary>
    /// Renderiza um <see cref="RefTable"/> como um cartão recolhível:
    /// cabeçalho com título/referência/copiar, cabeçalhos agrupados, realce em cruz (linha × coluna)
    /// ao passar o mouse, linha de leitura do valor apontado e notas.
    /// Clique numa célula copia o valor.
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

        /// <summary>Permite recolher o cartão clicando no título (padrão: sim).</summary>
        public bool Collapsible { get; set; } = true;

        /// <summary>
        /// Começa recolhido (só o título visível). Padrão: sim. As calculadoras usam False
        /// para mostrar o resultado direto. O estado escolhido pelo usuário é mantido quando
        /// a tabela é recalculada ou o tema muda.
        /// </summary>
        public bool StartCollapsed { get; set; } = true;

        private bool? _collapsed;
        private bool _builtDark;

        /// <summary>Expande (true) ou recolhe (false) todas as tabelas abertas.</summary>
        public static event Action<bool>? ExpandAllRequested;

        public static void ExpandAll(bool expand) => ExpandAllRequested?.Invoke(expand);

        public RefTableView()
        {
            Loaded += (_, _) =>
            {
                if (_builtDark != Theme.Dark && Table is not null)
                {
                    Rebuild(); // o tema mudou enquanto a aba estava fechada
                }

                Theme.Changed += OnThemeChanged;
                ExpandAllRequested += OnExpandAll;
            };
            Unloaded += (_, _) =>
            {
                Theme.Changed -= OnThemeChanged;
                ExpandAllRequested -= OnExpandAll;
            };
        }

        private void OnThemeChanged() => Rebuild();

        private void OnExpandAll(bool expand)
        {
            if (!Collapsible || _body is null)
            {
                return;
            }

            _collapsed = !expand;
            ApplyCollapsed();
        }

        public static readonly FontFamily UiFont = new("Segoe UI");
        private static readonly FontFamily Glyphs = new("Segoe MDL2 Assets");

        // Pincéis do tema atual (claro/escuro) — ver Theme
        private static Brush TextBrush => Theme.Text;
        private static Brush TitleBrush => Theme.TitleText;
        private static Brush MutedBrush => Theme.Muted;
        private static Brush CardBrush => Theme.Card;
        private static Brush CardHeaderBrush => Theme.Card;
        private static Brush CardBorderBrush => Theme.CardBorder;
        private static Brush RowBrush => Theme.Row;
        private static Brush AltRowBrush => Theme.AltRow;
        private static Brush RowHoverBrush => Theme.RowHover;
        private static Brush ColHoverBrush => Theme.ColHover;
        private static Brush CellHoverBrush => Theme.CellHover;
        private static Brush HighlightBrush => Theme.Highlight;
        private static Brush LineBrush => Theme.Line;
        private static Brush ReadoutBrush => Theme.Readout;
        private static Brush NoteBrush => Theme.Note;
        private static Brush NoteBorderBrush => Theme.NoteBorder;
        private static Brush NoteTextBrush => Theme.NoteText;

        private readonly List<Border[]> _cells = new();
        private readonly List<Border> _rows = new();
        private readonly List<Brush> _rowBackgrounds = new();
        private readonly List<string> _rowLabels = new();
        private Border[] _headerCells = Array.Empty<Border>();
        private string[] _columnLabels = Array.Empty<string>();
        private TextBlock? _readout;
        private Border? _body;
        private TextBlock? _chevron;
        private Brush _accent = Brushes.White;

        private static (Brush Accent, Brush Header, Brush Border, Brush Section) Palette(Accent accent) => Theme.Palette(accent);

        private void Rebuild()
        {
            _cells.Clear();
            _rows.Clear();
            _rowBackgrounds.Clear();
            _rowLabels.Clear();

            var table = Table;
            if (table is null)
            {
                Content = null;
                return;
            }

            _builtDark = Theme.Dark;
            var (accent, header, border, section) = Palette(table.Accent);
            _accent = accent;
            var columnCount = table.Columns.Count;
            var widths = table.Widths ?? Enumerable.Repeat(1.0, columnCount).ToArray();
            _columnLabels = BuildColumnLabels(table);

            // ---------------------------------------------------------- title bar
            var titleBar = new Grid();
            titleBar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            titleBar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            titleBar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            titleBar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            titleBar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _chevron = new TextBlock
            {
                Text = "", // ChevronDown
                FontFamily = Glyphs,
                FontSize = 10,
                Foreground = MutedBrush,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0),
                Visibility = Collapsible ? Visibility.Visible : Visibility.Collapsed
            };
            var title = new TextBlock
            {
                Text = table.Title,
                Foreground = TitleBrush,
                FontFamily = UiFont,
                FontSize = 13.5,
                FontWeight = FontWeights.SemiBold,
                TextWrapping = TextWrapping.Wrap,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(_chevron, 0);
            Grid.SetColumn(title, 1);
            titleBar.Children.Add(_chevron);
            titleBar.Children.Add(title);

            if (!string.IsNullOrEmpty(table.Reference))
            {
                var badge = new Border
                {
                    Background = section,
                    BorderBrush = border,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(9),
                    Padding = new Thickness(8, 1, 8, 2),
                    Margin = new Thickness(8, 0, 0, 0),
                    VerticalAlignment = VerticalAlignment.Center,
                    Child = new TextBlock { Text = table.Reference, Foreground = accent, FontFamily = UiFont, FontSize = 11 }
                };
                Grid.SetColumn(badge, 2);
                titleBar.Children.Add(badge);
            }

            var copy = new Button
            {
                Content = "", // Copy
                FontFamily = Glyphs,
                FontSize = 12,
                Foreground = MutedBrush,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Width = 28,
                Height = 24,
                Margin = new Thickness(6, 0, 0, 0),
                Cursor = Cursors.Hand,
                ToolTip = "Copiar tabela (colar no Excel)",
                Template = FlatButtonTemplate()
            };
            copy.Click += (_, e) =>
            {
                CopyToClipboard(ToTsv(table));
                ShowReadout("Tabela copiada — cole no Excel ou no Word.");
                e.Handled = true;
            };
            Grid.SetColumn(copy, 4);
            titleBar.Children.Add(copy);

            var titleBorder = new Border
            {
                Background = CardHeaderBrush,
                BorderBrush = LineBrush,
                BorderThickness = new Thickness(0, 0, 0, 1),
                Padding = new Thickness(14, 9, 8, 9),
                Cursor = Collapsible ? Cursors.Hand : null,
                Child = titleBar
            };
            if (Collapsible)
            {
                titleBorder.MouseLeftButtonUp += (_, _) => ToggleBody();
            }

            // ---------------------------------------------------------- table rows
            var rows = new StackPanel();
            if (table.Groups is { Count: > 0 })
            {
                rows.Children.Add(BuildHeaderRow(table.Groups.Select(g => (g.Text, g.Span)).ToList(), widths, header, border, out _));
            }

            rows.Children.Add(BuildHeaderRow(table.Columns.Select(c => (c, 1)).ToList(), widths, header, border, out var headerCells));
            _headerCells = headerCells;

            var stripe = 0;
            foreach (var row in table.Rows)
            {
                if (row.IsSection)
                {
                    rows.Children.Add(BuildSection(row.Cells[0], section, accent));
                    stripe = 0;
                    continue;
                }

                var background = row.IsHighlight ? HighlightBrush : stripe % 2 == 0 ? RowBrush : AltRowBrush;
                rows.Children.Add(BuildDataRow(row, widths, background, table.LeftAligned, row.IsHighlight));
                stripe++;
            }

            // ---------------------------------------------------------- readout + notes
            _readout = new TextBlock
            {
                Text = "Passe o mouse sobre um valor para ler linha × coluna · clique para copiar",
                Foreground = MutedBrush,
                FontFamily = UiFont,
                FontSize = 11.5,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(12, 6, 12, 6)
            };

            var bodyPanel = new StackPanel();
            bodyPanel.Children.Add(rows);
            bodyPanel.Children.Add(new Border
            {
                Background = ReadoutBrush,
                BorderBrush = LineBrush,
                BorderThickness = new Thickness(0, 1, 0, 0),
                Child = _readout
            });

            if (!string.IsNullOrEmpty(table.Notes))
            {
                var notes = new Grid { Margin = new Thickness(10, 8, 12, 9) };
                notes.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                notes.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                var icon = new TextBlock
                {
                    Text = "", // Info
                    FontFamily = Glyphs,
                    FontSize = 12,
                    Foreground = accent,
                    Margin = new Thickness(0, 2, 8, 0)
                };
                var text = new TextBlock
                {
                    Text = table.Notes,
                    Foreground = NoteTextBrush,
                    FontFamily = UiFont,
                    FontSize = 11.5,
                    LineHeight = 18,
                    TextWrapping = TextWrapping.Wrap
                };
                Grid.SetColumn(text, 1);
                notes.Children.Add(icon);
                notes.Children.Add(text);
                bodyPanel.Children.Add(new Border
                {
                    Background = NoteBrush,
                    BorderBrush = NoteBorderBrush,
                    BorderThickness = new Thickness(3, 0, 0, 0),
                    Margin = new Thickness(12, 4, 12, 12),
                    CornerRadius = new CornerRadius(0, 4, 4, 0),
                    Child = notes
                });
            }

            _body = new Border { Child = bodyPanel };

            var cardContent = new StackPanel();
            cardContent.Children.Add(titleBorder);
            cardContent.Children.Add(_body);

            var card = new Border
            {
                Background = CardBrush,
                BorderBrush = CardBorderBrush,
                BorderThickness = new Thickness(1, 1, 1, 1),
                CornerRadius = new CornerRadius(10),
                ClipToBounds = true,
                Child = cardContent
            };

            // accent strip on the left of the card
            var outer = new Grid { Margin = new Thickness(0, 6, 0, 12) };
            outer.Children.Add(card);
            outer.Children.Add(new Border
            {
                Width = 4,
                HorizontalAlignment = HorizontalAlignment.Left,
                Background = accent,
                CornerRadius = new CornerRadius(10, 0, 0, 10)
            });

            Content = outer;

            _collapsed ??= StartCollapsed;
            ApplyCollapsed();
        }

        private void ToggleBody()
        {
            _collapsed = !(_collapsed ?? false);
            ApplyCollapsed();
        }

        private void ApplyCollapsed()
        {
            if (_body is null || _chevron is null)
            {
                return;
            }

            var collapse = Collapsible && (_collapsed ?? false);
            _body.Visibility = collapse ? Visibility.Collapsed : Visibility.Visible;
            _chevron.Text = collapse ? "\uE76C" : "\uE70D"; // ChevronRight / ChevronDown
        }

        private static string[] BuildColumnLabels(RefTable table)
        {
            var labels = table.Columns.Select(c => c).ToArray();
            if (table.Groups is not { Count: > 0 })
            {
                return labels;
            }

            var column = 0;
            foreach (var group in table.Groups)
            {
                for (var i = 0; i < group.Span && column < labels.Length; i++, column++)
                {
                    if (string.IsNullOrWhiteSpace(group.Text))
                    {
                        continue;
                    }

                    labels[column] = string.IsNullOrWhiteSpace(labels[column]) ? group.Text : $"{group.Text} · {labels[column]}";
                }
            }

            return labels;
        }

        private Border BuildHeaderRow(IReadOnlyList<(string Text, int Span)> cells, IReadOnlyList<double> widths, Brush background, Brush line, out Border[] perColumn)
        {
            var grid = NewGrid(widths);
            perColumn = new Border[widths.Count];
            var column = 0;
            foreach (var (text, rawSpan) in cells)
            {
                if (column >= widths.Count)
                {
                    break;
                }

                var span = Math.Max(1, Math.Min(rawSpan, widths.Count - column));
                var isLast = column + span >= widths.Count;
                var cell = new Border
                {
                    BorderBrush = line,
                    BorderThickness = new Thickness(0, 0, isLast ? 0 : 1, 0),
                    Padding = new Thickness(6, 6, 6, 6),
                    Child = new TextBlock
                    {
                        Text = text,
                        Foreground = Brushes.White,
                        FontFamily = UiFont,
                        FontSize = 12,
                        FontWeight = FontWeights.SemiBold,
                        TextWrapping = TextWrapping.Wrap,
                        TextAlignment = TextAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    }
                };
                Grid.SetColumn(cell, column);
                Grid.SetColumnSpan(cell, span);
                grid.Children.Add(cell);
                for (var i = column; i < column + span; i++)
                {
                    perColumn[i] = cell;
                }

                column += span;
            }

            return new Border
            {
                Background = background,
                BorderBrush = line,
                BorderThickness = new Thickness(0, 0, 0, 1),
                Child = grid
            };
        }

        private Border BuildDataRow(RefRow row, IReadOnlyList<double> widths, Brush background, bool leftAligned, bool highlight)
        {
            var grid = NewGrid(widths);
            var rowIndex = _rows.Count;
            var cells = new Border[widths.Count];
            for (var c = 0; c < widths.Count; c++)
            {
                var text = c < row.Cells.Count ? row.Cells[c] : "";
                var isFirst = c == 0;
                var cell = new Border
                {
                    BorderBrush = LineBrush,
                    BorderThickness = new Thickness(0, 0, c == widths.Count - 1 ? 0 : 1, 0),
                    Padding = new Thickness(8, 5, 8, 5),
                    Background = Brushes.Transparent,
                    Cursor = Cursors.Hand,
                    Child = new TextBlock
                    {
                        Text = text,
                        Foreground = isFirst || highlight ? TitleBrush : TextBrush,
                        FontFamily = UiFont,
                        FontSize = 12.5,
                        FontWeight = isFirst || highlight ? FontWeights.SemiBold : FontWeights.Normal,
                        TextWrapping = TextWrapping.Wrap,
                        TextAlignment = leftAligned ? TextAlignment.Left : TextAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    }
                };

                var col = c;
                cell.MouseEnter += (_, _) => Hover(rowIndex, col, leftAligned);
                cell.MouseLeave += (_, _) => Unhover(rowIndex, col);
                cell.MouseLeftButtonUp += (_, _) =>
                {
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        CopyToClipboard(text);
                        ShowReadout($"Copiado: {text}");
                    }
                };

                Grid.SetColumn(cell, c);
                grid.Children.Add(cell);
                cells[c] = cell;
            }

            var rowBorder = new Border
            {
                Background = background,
                BorderBrush = LineBrush,
                BorderThickness = new Thickness(0, 0, 0, 1),
                Child = grid
            };

            _rows.Add(rowBorder);
            _rowBackgrounds.Add(background);
            _rowLabels.Add(row.Cells.Count > 0 ? row.Cells[0] : "");
            _cells.Add(cells);
            return rowBorder;
        }

        private void Hover(int row, int column, bool leftAligned)
        {
            _rows[row].Background = RowHoverBrush;

            // Column highlight is only useful for numeric lookup tables.
            if (!leftAligned && column > 0)
            {
                foreach (var r in _cells)
                {
                    r[column].Background = ColHoverBrush;
                }

                _cells[row][column].Background = CellHoverBrush;
                if (column < _headerCells.Length && _headerCells[column] is { } h)
                {
                    h.Background = _accent;
                }
            }

            var value = ((TextBlock)_cells[row][column].Child).Text;
            if (column == 0)
            {
                ShowReadout(value);
            }
            else
            {
                var colLabel = column < _columnLabels.Length ? _columnLabels[column] : "";
                ShowReadout($"{_rowLabels[row]}  ×  {colLabel}   →   {value}");
            }
        }

        private void Unhover(int row, int column)
        {
            _rows[row].Background = _rowBackgrounds[row];
            if (column > 0)
            {
                foreach (var r in _cells)
                {
                    r[column].Background = Brushes.Transparent;
                }

                if (column < _headerCells.Length && _headerCells[column] is { } h)
                {
                    h.Background = Brushes.Transparent;
                }
            }
        }

        private void ShowReadout(string text)
        {
            if (_readout is null)
            {
                return;
            }

            _readout.Text = text;
            _readout.Foreground = TitleBrush;
        }

        private static Grid NewGrid(IReadOnlyList<double> widths)
        {
            var grid = new Grid();
            foreach (var w in widths)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(w, GridUnitType.Star) });
            }

            return grid;
        }

        private static Border BuildSection(string text, Brush background, Brush accent) => new()
        {
            Background = background,
            Padding = new Thickness(12, 5, 8, 5),
            BorderBrush = LineBrush,
            BorderThickness = new Thickness(0, 0, 0, 1),
            Child = new TextBlock
            {
                Text = text,
                Foreground = accent,
                FontFamily = UiFont,
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                TextWrapping = TextWrapping.Wrap
            }
        };

        public static string ToTsv(RefTable table)
        {
            var sb = new StringBuilder();
            sb.AppendLine(table.Title + (string.IsNullOrEmpty(table.Reference) ? "" : $" ({table.Reference})"));
            sb.AppendLine(string.Join('\t', BuildColumnLabels(table)));
            foreach (var row in table.Rows)
            {
                sb.AppendLine(string.Join('\t', row.Cells));
            }

            return sb.ToString();
        }

        private static void CopyToClipboard(string text)
        {
            try
            {
                Clipboard.SetText(text);
            }
            catch (System.Runtime.InteropServices.COMException)
            {
                // área de transferência ocupada por outro programa; ignora
            }
        }

        private static ControlTemplate FlatButtonTemplate()
        {
            var template = new ControlTemplate(typeof(Button));
            var border = new FrameworkElementFactory(typeof(Border), "Bd");
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(4));
            border.SetValue(Border.BackgroundProperty, Brushes.Transparent);
            var presenter = new FrameworkElementFactory(typeof(ContentPresenter));
            presenter.SetValue(HorizontalAlignmentProperty, HorizontalAlignment.Center);
            presenter.SetValue(VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(presenter);
            template.VisualTree = border;
            var hover = new Trigger { Property = IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BackgroundProperty, Theme.ButtonHover, "Bd"));
            template.Triggers.Add(hover);
            return template;
        }

        private static Brush Freeze(string hex)
        {
            var brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;
            brush.Freeze();
            return brush;
        }
    }
}
