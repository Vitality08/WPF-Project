using System.Windows;
using System.Windows.Controls;

namespace SalonFrumusete.Controls
{
    public partial class IndicatorStare : UserControl
    {
        public static readonly DependencyProperty NivelProperty =
            DependencyProperty.Register(
                nameof(Nivel), typeof(int), typeof(IndicatorStare),
                new PropertyMetadata(0, OnNivelChanged));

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
            control.txtNivel.Text = $"{e.NewValue}% activ";
        }
    }
}