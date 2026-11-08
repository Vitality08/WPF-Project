using System.Windows;
using System.Windows.Controls;

namespace SalonFrumusete.Controls
{
    public partial class IndicatorStare : UserControl
    {
        public static readonly DependencyProperty NivelProperty =
        DependencyProperty.Register(
            nameof(Nivel), typeof(int), typeof(IndicatorStare),
            new PropertyMetadata(0, new PropertyChangedCallback(OnNivelChanged)),
            new ValidateValueCallback(ValidateNivel));

        public int Nivel
        {
            get => (int)GetValue(NivelProperty);
            set => SetValue(NivelProperty, value);
        }

        public IndicatorStare()
        {
            InitializeComponent();
        }

        private static void OnNivelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (IndicatorStare)d;
            int valoareNoua = (int)e.NewValue; // Corectat: valoareNoua fără spațiu

            // Asigură-te că în xaml ai un control cu x:Name="txtNivel" sau adaptează după elementul tău
            if (control.txtNivel != null)
            {
                control.txtNivel.Text = $"{valoareNoua}% activ";
            }
        }
        private static bool ValidateNivel(object value)
        {
            int val = (int)value;
            return val >= 0 && val <= 100;
        }
    }
}