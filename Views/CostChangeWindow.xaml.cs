using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using SalonKrasotyApp.ModelEF;

namespace SalonKrasotyApp
{
    public partial class CostChangeWindow : Window
    {
        public CostChangeWindow() { InitializeComponent(); Loaded += OnLoaded; }

        void OnLoaded(object sender, RoutedEventArgs e)
        {
            decimal sum = 0;
            foreach (int id in Program.SelectedIds) sum += Program.Db.Product.Find(id).Cost;
            DeltaBox.Text = (sum / Program.SelectedIds.Count).ToString("N2");
        }

        void Apply_Click(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(DeltaBox.Text.Replace('.', ','), out decimal delta))
            { MessageBox.Show("Введите число."); return; }
            foreach (int id in Program.SelectedIds)
            {
                Product p = Program.Db.Product.Find(id);
                if (p.Cost + delta < 0)
                { MessageBox.Show("Цена \"" + p.Title + "\" не может стать отрицательной."); return; }
                p.Cost += delta;
            }
            try { Program.Db.SaveChanges(); DialogResult = true; }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        void Cancel_Click(object sender, RoutedEventArgs e) { DialogResult = false; }
    }
}