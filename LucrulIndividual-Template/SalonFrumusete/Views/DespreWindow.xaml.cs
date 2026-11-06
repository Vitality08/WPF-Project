using System.Windows;

namespace SalonFrumusete.Views
{
    public partial class DespreWindow : Window
    {
        public DespreWindow()
        {
            InitializeComponent();
        }

        private void BtnInchide_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}