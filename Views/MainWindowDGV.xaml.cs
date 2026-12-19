using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SalonKrasotyApp.ModelEF;
using SalonKrasotyApp.Services;   
using SalonKrasotyApp.ViewModels; 

namespace SalonKrasotyApp
{
    public partial class MainWindowDGV : Window
    {
        List<Product> all = new List<Product>();
        int page = 1, pages = 1;
        const int PageSize = 20;

        public MainWindowDGV()
        {
            InitializeComponent();
            SortBox.ItemsSource = new List<string> { "Без сортировки", "Название", "Стоимость" };
            SortBox.SelectedIndex = 0;
            var mans = Program.Db.Manufacturer.Select(m => m.Name).OrderBy(n => n).ToList();
            mans.Insert(0, "Все производители");
            FilterBox.ItemsSource = mans;
            FilterBox.SelectedIndex = 0;
            Refresh();
        }

        void Refresh()
        {
            all = ProductHelper.GetProducts(SearchBox.Text, (string)FilterBox.SelectedItem,
                                            (string)SortBox.SelectedItem, DescCheck.IsChecked == true);
            if (SearchBox.Text != "" && all.Count == 0)
                MessageBox.Show("По запросу \"" + SearchBox.Text + "\" ничего не найдено.");
            page = 1;
            pages = Math.Max(1, (all.Count + PageSize - 1) / PageSize);
            ShowPage();
        }

        void ShowPage()
        {
            ProductGrid.ItemsSource = all.Skip((page - 1) * PageSize).Take(PageSize)
                                         .Select(p => new ProductRow(p)).ToList();
            int from = (page - 1) * PageSize + 1, to = Math.Min(page * PageSize, all.Count);
            RangeText.Text = all.Count == 0
                ? "Ничего не найдено (в базе " + Program.Db.Product.Count() + " товаров)"
                : "Товары с " + from + " по " + to + " (отобрано " + all.Count + " из " + Program.Db.Product.Count() + ")";
            ShowPages();
        }

        void ShowPages()
        {
            PagesPanel.Children.Clear();
            for (int i = 1; i <= pages; i++)
            {
                int n = i; // копия для замыкания
                var b = new Button { Content = n.ToString(), Width = 30, Height = 26, Margin = new Thickness(2, 0, 0, 0) };
                if (n == page) b.Background = Brushes.LightBlue;
                b.Click += (s, e) => { page = n; ShowPage(); };
                PagesPanel.Children.Add(b);
            }
            LeftBtn.IsEnabled = page > 1;
            RightBtn.IsEnabled = page < pages;
        }

        void Filter_Changed(object sender, RoutedEventArgs e) { if (IsLoaded) Refresh(); }
        void Left_Click(object sender, RoutedEventArgs e) { page--; ShowPage(); }
        void Right_Click(object sender, RoutedEventArgs e) { page++; ShowPage(); }

        ProductRow Current()
        {
            var row = ProductGrid.SelectedItem as ProductRow;
            if (row == null) MessageBox.Show("Сначала выберите товар в списке.");
            return row;
        }

        void Add_Click(object sender, RoutedEventArgs e)
        {
            var w = new ProductEditWindow { Owner = this, Product = null };
            if (w.ShowDialog() == true) Refresh();
        }

        void Edit_Click(object sender, RoutedEventArgs e)
        {
            var row = Current(); if (row == null) return;
            var w = new ProductEditWindow { Owner = this, Product = Program.Db.Product.Find(row.ID) };
            if (w.ShowDialog() == true) Refresh();
        }

        void Delete_Click(object sender, RoutedEventArgs e)
        {
            var row = Current(); if (row == null) return;
            ProductHelper.DeleteProduct(row.ID);
            Refresh();
        }

        void Cost_Click(object sender, RoutedEventArgs e)
        {
            Program.SelectedIds = ProductGrid.SelectedItems.Cast<ProductRow>().Select(r => r.ID).ToList();
            if (Program.SelectedIds.Count == 0) { MessageBox.Show("Выделите товары (Ctrl + клик)."); return; }
            var w = new CostChangeWindow { Owner = this };
            if (w.ShowDialog() == true) Refresh();
        }

        void Attached_Click(object sender, RoutedEventArgs e)
        {
            var row = Current(); if (row == null) return;
            var w = new AttachedWindow { Owner = this, Product = Program.Db.Product.Find(row.ID) };
            w.ShowDialog();
            Refresh();
        }

        void Sales_Click(object sender, RoutedEventArgs e)
        {
            var row = Current(); if (row == null) return;
            var w = new SalesWindow { Owner = this, Product = Program.Db.Product.Find(row.ID) };
            w.ShowDialog();
            Refresh();
        }
    }
}