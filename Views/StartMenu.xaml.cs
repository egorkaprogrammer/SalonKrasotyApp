using System.Windows;

namespace SalonKrasotyApp.Views
{
    public partial class StartMenu : Window
    {
        public Window ReturnTo;

        public StartMenu()
        {
            InitializeComponent();
            Loaded += (s, e) => BackBtn.Visibility =
                ReturnTo == null ? Visibility.Collapsed : Visibility.Visible;
        }

        private void Dgv_Click(object sender, RoutedEventArgs e) { Open(new MainWindowDGV()); }
        private void Uc_Click(object sender, RoutedEventArgs e) { Open(new MainWindowUC()); }
        private void Open(Window w)
        {
            w.Closed += (s, e) => Show();  
            w.Show();
            Hide();
        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            ReturnTo.Show();
            Close();
        }
    }
}