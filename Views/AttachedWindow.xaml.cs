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
    public partial class AttachedWindow : Window
    {
        public Product Product { get; set; }

        public AttachedWindow() { InitializeComponent(); Loaded += OnLoaded; }

        void OnLoaded(object sender, RoutedEventArgs e)
        {
            HeaderText.Text = "Рекомендуемые для: " + Product.Title;
            AllGrid.ItemsSource = Program.Db.Product.OrderBy(p => p.Title).ToList();
            ShowRecommended();
        }

        void ShowRecommended()
        {
            RecGrid.ItemsSource = Product.Product1.OrderBy(p => p.Title).ToList();
        }

        void Add_Click(object sender, RoutedEventArgs e)
        {
            var p = AllGrid.SelectedItem as Product;
            if (p == null) { MessageBox.Show("Выберите товар слева."); return; }
            if (p.ID == Product.ID) { MessageBox.Show("Нельзя рекомендовать товар самому себе."); return; }
            if (!p.IsActive) { MessageBox.Show("Нельзя рекомендовать неактивный товар."); return; }
            if (Product.Product1.Contains(p)) { MessageBox.Show("Товар уже в списке."); return; }
            Product.Product1.Add(p);
            Save();
        }

        void Remove_Click(object sender, RoutedEventArgs e)
        {
            var p = RecGrid.SelectedItem as Product;
            if (p == null) { MessageBox.Show("Выберите товар справа."); return; }
            Product.Product1.Remove(p);
            Save();
        }

        void Save()
        {
            try { Program.Db.SaveChanges(); ShowRecommended(); }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        void Close_Click(object sender, RoutedEventArgs e) { Close(); }
    }
}