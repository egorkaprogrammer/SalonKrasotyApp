using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SalonKrasotyApp.ViewModels;

namespace SalonKrasotyApp
{
    public partial class ProductCard : UserControl
    {
        public event Action<string, int> Notify;
        readonly ProductRow row;

        public ProductCard(ProductRow r)
        {
            InitializeComponent();
            row = r;
            Pic.Source = r.Picture;
            TitleText.Text = r.Title + " (" + r.AttachedCount + ")";
            DescText.Text = r.Description;
            ManText.Text = r.Manufacturer;
            CostText.Text = "Цена: " + r.Cost.ToString("N2");
            SalesText.Text = "Продажи: " + r.SalesSum.ToString("N2");
            ActiveMark.Fill = r.IsActive ? Brushes.LightGreen : Brushes.Red;
            Paint();
        }

        void Paint()
        {
            Root.Background = Program.SelectedIds.Contains(row.ID) ? Brushes.LightSteelBlue
                            : (row.IsActive ? Brushes.White : Brushes.LightGray);
        }

        void Card_Left(object sender, MouseButtonEventArgs e) { Notify?.Invoke("edit", row.ID); }

        void Card_Right(object sender, MouseButtonEventArgs e)
        {
            if (Program.SelectedIds.Contains(row.ID)) Program.SelectedIds.Remove(row.ID);
            else Program.SelectedIds.Add(row.ID);
            Paint();
            Notify?.Invoke("select", row.ID);
        }

        void Sales_Click(object sender, RoutedEventArgs e) { Notify?.Invoke("sales", row.ID); }
        void Delete_Click(object sender, RoutedEventArgs e) { Notify?.Invoke("delete", row.ID); }
    }
}