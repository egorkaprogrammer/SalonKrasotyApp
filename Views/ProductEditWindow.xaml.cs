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
using System.IO;
using SalonKrasotyApp.ModelEF;
using SalonKrasotyApp.Helpers;

namespace SalonKrasotyApp
{
    public partial class ProductEditWindow : Window
    {
        public Product Product { get; set; }   // null = добавление
        string imagePath = "";

        public ProductEditWindow()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            Closing += OnClosing;
        }

        void OnLoaded(object sender, RoutedEventArgs e)
        {
            ManBox.ItemsSource = Program.Db.Manufacturer.OrderBy(m => m.Name).ToList();
            ManBox.DisplayMemberPath = "Name";
            ManBox.SelectedValuePath = "ID";
            if (Product == null)
            {
                Title = "Добавление товара";
                ActiveCheck.IsChecked = true;
                Pic.Source = ImageHelper.Load(null);
            }
            else
            {
                Title = "Изменение товара " + Product.ID;
                IdBox.Text = Product.ID.ToString();
                TitleBox.Text = Product.Title;
                CostBox.Text = Product.Cost.ToString();
                DescBox.Text = Product.Description;
                ActiveCheck.IsChecked = Product.IsActive;
                ManBox.SelectedValue = Product.ManufacturerID;
                imagePath = Product.MainImagePath;
                Pic.Source = ImageHelper.Load(imagePath);
            }
        }

        void Choose_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "Изображения|*.jpg;*.jpeg;*.png" };
            if (dlg.ShowDialog() != true) return;
            if (new FileInfo(dlg.FileName).Length > 2 * 1024 * 1024)
            { MessageBox.Show("Файл больше 2 МБ."); return; }
            int i = dlg.FileName.IndexOf("Товары салона красоты");
            if (i < 0) { MessageBox.Show("Файл должен лежать в папке \"Товары салона красоты\"."); return; }
            imagePath = dlg.FileName.Substring(i);
            Pic.Source = ImageHelper.Load(dlg.FileName);
        }

        void Save_Click(object sender, RoutedEventArgs e)
        {
            if (TitleBox.Text.Trim() == "") { MessageBox.Show("Введите наименование."); return; }
            if (!decimal.TryParse(CostBox.Text.Replace('.', ','), out decimal cost) || cost < 0)
            { MessageBox.Show("Стоимость — число не меньше 0."); return; }
            bool isNew = Product == null;
            if (isNew) Product = new Product();
            Product.Title = TitleBox.Text.Trim();
            Product.Cost = cost;
            Product.Description = DescBox.Text;
            Product.IsActive = ActiveCheck.IsChecked == true;
            Product.ManufacturerID = (int?)ManBox.SelectedValue;
            if (imagePath != "") Product.MainImagePath = imagePath;
            if (isNew) Program.Db.Product.Add(Product);
            try { Program.Db.SaveChanges(); DialogResult = true; }
            catch (Exception ex)
            {
                if (isNew) Program.Db.Product.Remove(Product);
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        void Cancel_Click(object sender, RoutedEventArgs e) { DialogResult = false; }

        // отмена без сохранения — откатываем несохранённые правки
        void OnClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (DialogResult == true || Product == null) return;
            var entry = Program.Db.Entry(Product);
            if (entry.State != Microsoft.EntityFrameworkCore.EntityState.Detached) entry.Reload();
        }
    }
}