using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SalonFrumusete.Controls
{
    public static class AttachedProperties
    {
        public static readonly DependencyProperty HighlightBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HighlightBackground",
                typeof(Brush),
                typeof(AttachedProperties),
                new PropertyMetadata(Brushes.Transparent, OnHighlightBackgroundChanged));

        public static void SetHighlightBackground(UIElement element, Brush value) =>
            element.SetValue(HighlightBackgroundProperty, value);

        public static Brush GetHighlightBackground(UIElement element) =>
            (Brush)element.GetValue(HighlightBackgroundProperty);

        private static void OnHighlightBackgroundChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBox textBox)
            {
                textBox.GotFocus -= TextBox_GotFocus;
                textBox.LostFocus -= TextBox_LostFocus;

                textBox.GotFocus += TextBox_GotFocus;
                textBox.LostFocus += TextBox_LostFocus;
            }
        }

        private static void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.Background = GetHighlightBackground(textBox);
            }
        }

        private static void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.ClearValue(Control.BackgroundProperty);
            }
        }
    }
}