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
    public partial class SaleEditWindow : Window
    {
        public ProductSale Sale { get; set; }      // null = добавление
        public int DefaultProductId { get; set; }

        public SaleEditWindow()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            Closing += OnClosing;
        }

        void OnLoaded(object sender, RoutedEventArgs e)
        {
            ProductBox.ItemsSource = Program.Db.Product.OrderBy(p => p.Title).ToList();
            ProductBox.DisplayMemberPath = "Title";
            ProductBox.SelectedValuePath = "ID";
            if (Sale == null)
            {
                Title = "Новая продажа";
                DatePicker.SelectedDate = DateTime.Today;
                TimeBox.Text = DateTime.Now.ToString("HH:mm");
                QtyBox.Text = "1";
                ProductBox.SelectedValue = DefaultProductId;
            }
            else
            {
                Title = "Изменение продажи " + Sale.ID;
                IdBox.Text = Sale.ID.ToString();
                DatePicker.SelectedDate = Sale.SaleDate;
                TimeBox.Text = Sale.SaleDate.ToString("HH:mm");
                QtyBox.Text = Sale.Quantity.ToString();
                ProductBox.SelectedValue = Sale.ProductID;
            }
        }

        void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(QtyBox.Text, out int qty) || qty <= 0)
            { MessageBox.Show("Количество — целое число больше 0."); return; }
            if (!TimeSpan.TryParse(TimeBox.Text, out TimeSpan time))
            { MessageBox.Show("Время в формате ЧЧ:ММ."); return; }
            bool isNew = Sale == null;
            if (isNew) Sale = new ProductSale();
            Sale.SaleDate = (DatePicker.SelectedDate ?? DateTime.Today).Date + time;
            Sale.Quantity = qty;
            Sale.ProductID = (int)ProductBox.SelectedValue;
            if (isNew) Program.Db.ProductSale.Add(Sale);
            try { Program.Db.SaveChanges(); DialogResult = true; }
            catch (Exception ex)
            {
                if (isNew) Program.Db.ProductSale.Remove(Sale);
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        void Cancel_Click(object sender, RoutedEventArgs e) { DialogResult = false; }

        void OnClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (DialogResult == true || Sale == null) return;
            var entry = Program.Db.Entry(Sale);
            if (entry.State != Microsoft.EntityFrameworkCore.EntityState.Detached) entry.Reload();
        }
    }
}