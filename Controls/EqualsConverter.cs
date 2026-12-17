using System.Globalization;
using System.Windows.Data;

namespace RefTab.Controls
{
    /// <summary>
    /// Liga um grupo de RadioButtons a uma propriedade string:
    /// IsChecked = (valor == ConverterParameter); ao marcar, grava o parâmetro na propriedade.
    /// </summary>
    public sealed class EqualsConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            string.Equals(value?.ToString(), parameter?.ToString(), StringComparison.Ordinal);

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            value is true ? parameter?.ToString() : Binding.DoNothing;
    }
}
