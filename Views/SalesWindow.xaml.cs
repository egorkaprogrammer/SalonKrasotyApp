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
    public partial class SalesWindow : Window
    {
        public Product Product { get; set; }

        public SalesWindow() { InitializeComponent(); Loaded += OnLoaded; }

        void OnLoaded(object sender, RoutedEventArgs e)
        {
            ProductBox.ItemsSource = Program.Db.Product.OrderBy(p => p.Title).ToList();
            ProductBox.DisplayMemberPath = "Title";
            ProductBox.SelectedValuePath = "ID";
            ProductBox.SelectedValue = Product.ID;
            ShowSales();
        }

        void ShowSales()
        {
            HeaderText.Text = "Продажи: " + Product.Title;
            SalesGrid.ItemsSource = Program.Db.ProductSale
                .Where(s => s.ProductID == Product.ID)
                .OrderByDescending(s => s.SaleDate).ToList();
        }

        void ProductBox_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (ProductBox.SelectedValue == null) return;
            Product = Program.Db.Product.Find((int)ProductBox.SelectedValue);
            ShowSales();
        }

        void Add_Click(object sender, RoutedEventArgs e)
        {
            var w = new SaleEditWindow { Owner = this, Sale = null, DefaultProductId = Product.ID };
            if (w.ShowDialog() == true) ShowSales();
        }

        void Edit_Click(object sender, RoutedEventArgs e)
        {
            var s = SalesGrid.SelectedItem as ProductSale;
            if (s == null) { MessageBox.Show("Выберите запись."); return; }
            var w = new SaleEditWindow { Owner = this, Sale = s };
            if (w.ShowDialog() == true) ShowSales();
        }

        void Delete_Click(object sender, RoutedEventArgs e)
        {
            var s = SalesGrid.SelectedItem as ProductSale;
            if (s == null) { MessageBox.Show("Выберите запись."); return; }
            if (MessageBox.Show("Удалить запись о продаже?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            Program.Db.ProductSale.Remove(s);
            try { Program.Db.SaveChanges(); ShowSales(); }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        void Close_Click(object sender, RoutedEventArgs e) { Close(); }
    }
}