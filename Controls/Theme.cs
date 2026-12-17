using System.Windows;
using System.Windows.Media;
using RefTab.Models;

namespace RefTab.Controls
{
    /// <summary>
    /// Tema claro (padrão visual do Deck Builder) e tema escuro.
    /// Os pincéis vão para Application.Resources e o XAML os usa com {DynamicResource …},
    /// assim a troca de tema é imediata. Os cartões de tabela (RefTableView) são reconstruídos
    /// pelo evento <see cref="Changed"/>.
    /// </summary>
    public static class Theme
    {
        public static bool Dark { get; private set; }

        public static event Action? Changed;

        // chave → (claro, escuro)
        private static readonly (string Key, string Light, string Dark)[] Keys =
        {
            ("Bg", "#F2F4F7", "#0F151D"),
            ("Card", "#FFFFFF", "#18202B"),
            ("Panel", "#F7F9FB", "#141B25"),
            ("Border", "#DDE3EA", "#2A3646"),
            ("Line", "#E8ECF0", "#232E3C"),
            ("Frame", "#9FB0C2", "#2A3646"),
            ("Title", "#14324F", "#E6EEF7"),
            ("Text", "#1E2A36", "#D6E2F0"),
            ("TextSec", "#5B6B7C", "#93A4B8"),
            ("Label", "#2A3A4A", "#B9C7D6"),
            ("Hint", "#8A97A5", "#6F8196"),
            ("InputBorder", "#C9D2DC", "#364559"),
            ("InputHover", "#8DB3D9", "#4E77A3"),
            ("InputFocus", "#F7FBFF", "#132235"),
            ("Hover", "#EAF2FB", "#1F2D3F"),
            ("Pressed", "#D6E6F7", "#263A52"),
            ("Selection", "#CFE3F7", "#24466B"),
            ("Accent", "#2E75B6", "#4A90D9"),
            ("AccentHover", "#245F94", "#3C7DC4"),
            ("AccentPressed", "#1B4A75", "#2F6AA8"),
            ("GridHeader", "#1B3A5C", "#1E3A5A"),
            ("Sidebar", "#1B3A5C", "#0C1825"),
            ("NavHover", "#24476B", "#152A40"),
            ("NavSelected", "#2B5683", "#1E3D5F"),
        };

        // ---------------------------------------------------------- pincéis dos cartões de tabela
        public static Brush Text { get; private set; } = Brushes.Black;
        public static Brush TitleText { get; private set; } = Brushes.Black;
        public static Brush Muted { get; private set; } = Brushes.Gray;
        public static Brush Card { get; private set; } = Brushes.White;
        public static Brush CardBorder { get; private set; } = Brushes.Gray;
        public static Brush Row { get; private set; } = Brushes.White;
        public static Brush AltRow { get; private set; } = Brushes.White;
        public static Brush RowHover { get; private set; } = Brushes.White;
        public static Brush ColHover { get; private set; } = Brushes.White;
        public static Brush CellHover { get; private set; } = Brushes.White;
        public static Brush Highlight { get; private set; } = Brushes.White;
        public static Brush Line { get; private set; } = Brushes.Gray;
        public static Brush Readout { get; private set; } = Brushes.White;
        public static Brush Note { get; private set; } = Brushes.White;
        public static Brush NoteBorder { get; private set; } = Brushes.Gray;
        public static Brush NoteText { get; private set; } = Brushes.Black;
        public static Brush ButtonHover { get; private set; } = Brushes.White;

        /// <summary>(acento, fundo do cabeçalho, borda do selo, fundo de seção) por cor de destaque.</summary>
        public static (Brush Accent, Brush Header, Brush Border, Brush Section) Palette(Accent accent) => Dark
            ? accent switch
            {
                Accent.Amber => (B("#F0A23B"), B("#5A3A10"), B("#6E4A18"), B("#2A1F12")),
                Accent.Teal => (B("#3BCCC0"), B("#12494A"), B("#1D5E5C"), B("#11282A")),
                Accent.Violet => (B("#A98BF0"), B("#3A2266"), B("#4C3280"), B("#1E1830")),
                Accent.Rose => (B("#F2789A"), B("#5E1D33"), B("#733048"), B("#2A161E")),
                Accent.Green => (B("#62D27A"), B("#1D4A28"), B("#2B5E37"), B("#14261A")),
                _ => (B("#62B2FF"), B("#1E3A5A"), B("#2E5378"), B("#142438"))
            }
            : accent switch
            {
                Accent.Amber => (B("#B86E00"), B("#6B4306"), B("#E9C58C"), B("#FDF3E3")),
                Accent.Teal => (B("#16857D"), B("#0F4F4B"), B("#9ED3CE"), B("#E6F5F4")),
                Accent.Violet => (B("#6B4FBF"), B("#3D2B73"), B("#C6B8EA"), B("#F1ECFA")),
                Accent.Rose => (B("#B83A62"), B("#6E1F38"), B("#E8B3C4"), B("#FBEAF0")),
                Accent.Green => (B("#2B8443"), B("#1C5A2D"), B("#A9D8B6"), B("#E7F5EB")),
                _ => (B("#2E75B6"), B("#1B3A5C"), B("#9CC3E6"), B("#EEF5FC"))
            };

        public static void Apply(bool dark)
        {
            Dark = dark;
            var res = Application.Current.Resources;
            foreach (var (key, light, darkHex) in Keys)
            {
                res[key] = B(dark ? darkHex : light);
            }

            string P(string light, string darkHex) => dark ? darkHex : light;
            Text = B(P("#1E2A36", "#D6E2F0"));
            TitleText = B(P("#14324F", "#EEF3F9"));
            Muted = B(P("#5B6B7C", "#93A4B8"));
            Card = B(P("#FFFFFF", "#18202B"));
            CardBorder = B(P("#DDE3EA", "#2A3646"));
            Row = B(P("#FFFFFF", "#18202B"));
            AltRow = B(P("#F7F9FB", "#1C2531"));
            RowHover = B(P("#EAF2FB", "#22324A"));
            ColHover = B(P("#EEF5FC", "#1E2E44"));
            CellHover = B(P("#CFE3F7", "#2C5D96"));
            Highlight = B(P("#E3EEF9", "#1B3352"));
            Line = B(P("#E8ECF0", "#263142"));
            Readout = B(P("#F7F9FB", "#141B25"));
            Note = B(P("#EEF5FC", "#132235"));
            NoteBorder = B(P("#9CC3E6", "#2E5E8E"));
            NoteText = B(P("#29435C", "#B9D3EC"));
            ButtonHover = B(P("#EAF2FB", "#263A52"));

            Changed?.Invoke();
        }

        private static Brush B(string hex)
        {
            var brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;
            brush.Freeze();
            return brush;
        }
    }
}
