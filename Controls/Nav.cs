using System.Windows;

namespace RefTab.Controls
{
    /// <summary>Texto curto exibido abaixo do nome de cada seção no menu lateral.</summary>
    public static class Nav
    {
        public static readonly DependencyProperty SubtitleProperty =
            DependencyProperty.RegisterAttached("Subtitle", typeof(string), typeof(Nav), new PropertyMetadata(""));

        public static string GetSubtitle(DependencyObject o) => (string)o.GetValue(SubtitleProperty);

        public static void SetSubtitle(DependencyObject o, string value) => o.SetValue(SubtitleProperty, value);
    }
}
