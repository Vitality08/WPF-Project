using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SalonFrumusete.Controls
{
    public static class AttachedProperties
    {
        // Proprietate atașată pentru a schimba culoarea de fundal la focus
        public static readonly DependencyProperty HighlightBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "HighlightBackground",
                typeof(Brush),
                typeof(AttachedProperties),
                new PropertyMetadata(Brushes.White, OnHighlightBackgroundChanged));

        public static void SetHighlightBackground(UIElement element, Brush value) =>
            element.SetValue(HighlightBackgroundProperty, value);

        public static Brush GetHighlightBackground(UIElement element) =>
            (Brush)element.GetValue(HighlightBackgroundProperty);

        private static void OnHighlightBackgroundChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBox textBox)
            {
                // Curățăm evenimentele anterioare ca să evitam dublarea lor
                textBox.GotFocus -= TextBox_GotFocus;
                textBox.LostFocus -= TextBox_LostFocus;

                // Abonăm evenimentele noi
                textBox.GotFocus += TextBox_GotFocus;
                textBox.LostFocus += TextBox_LostFocus;
            }
        }

        private static void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                // Preluăm culoarea setată prin proprietatea atașată
                Brush highlightBrush = GetHighlightBackground(textBox);
                textBox.Background = highlightBrush;
            }
        }

        private static void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                // Revenim la culoarea standard albă sau transparentă la pierderea focusului
                textBox.Background = Brushes.White;
            }
        }
    }
}