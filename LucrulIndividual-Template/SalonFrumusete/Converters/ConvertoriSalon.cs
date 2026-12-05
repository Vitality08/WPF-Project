using System;
using System.Globalization;
using System.Windows.Data;

namespace SalonFrumusete.Converters
{
    public sealed class ConfirmareTextConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is true ? "Confirmată" : "În așteptare";

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}