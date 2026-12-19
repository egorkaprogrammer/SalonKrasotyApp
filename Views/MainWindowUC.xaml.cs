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
    public partial class MainWindowUC : Window
    {
        List<Product> all = new List<Product>();
        int page = 1, pages = 1;
        const int PageSize = 20;

        public MainWindowUC()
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
            UpdateGroupButtons();
        }

        void ShowPage()
        {
            CardsPanel.Children.Clear();
            foreach (var p in all.Skip((page - 1) * PageSize).Take(PageSize))
            {
                var card = new ProductCard(new ProductRow(p));
                card.Notify += Card_Notify;
                CardsPanel.Children.Add(card);
            }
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
                int n = i;
                var b = new Button { Content = n.ToString(), Width = 30, Height = 26, Margin = new Thickness(2, 0, 0, 0) };
                if (n == page) b.Background = Brushes.LightBlue;
                b.Click += (s, e) => { page = n; ShowPage(); };
                PagesPanel.Children.Add(b);
            }
            LeftBtn.IsEnabled = page > 1;
            RightBtn.IsEnabled = page < pages;
        }

        void Card_Notify(string action, int id)
        {
            if (action == "select") { UpdateGroupButtons(); return; }
            if (action == "edit")
            {
                var w = new ProductEditWindow { Owner = this, Product = Program.Db.Product.Find(id) };
                if (w.ShowDialog() == true) Refresh();
                return;
            }
            if (action == "delete") { ProductHelper.DeleteProduct(id); Refresh(); return; }
            if (action == "sales")
            {
                var w = new SalesWindow { Owner = this, Product = Program.Db.Product.Find(id) };
                w.ShowDialog();
                Refresh();
                return;
            }
        }

        void UpdateGroupButtons()
        {
            var vis = Program.SelectedIds.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            CostBtn.Visibility = vis;
            AttachedBtn.Visibility = vis;
        }

        void Filter_Changed(object sender, RoutedEventArgs e) { if (IsLoaded) Refresh(); }
        void Left_Click(object sender, RoutedEventArgs e) { page--; ShowPage(); }
        void Right_Click(object sender, RoutedEventArgs e) { page++; ShowPage(); }

        void Add_Click(object sender, RoutedEventArgs e)
        {
            var w = new ProductEditWindow { Owner = this, Product = null };
            if (w.ShowDialog() == true) Refresh();
        }

        void Cost_Click(object sender, RoutedEventArgs e)
        {
            var w = new CostChangeWindow { Owner = this };
            if (w.ShowDialog() == true) Refresh();
        }

        void Attached_Click(object sender, RoutedEventArgs e)
        {
            var w = new AttachedWindow { Owner = this, Product = Program.Db.Product.Find(Program.SelectedIds[0]) };
            w.ShowDialog();
            Refresh();
        }
    }
}