using System;
using System.Collections.Generic;
using System.Text;
using System;
using System.Linq;
using System.Windows;
using SalonKrasotyApp.ModelEF;

namespace SalonKrasotyApp.Services
{
    // общая логика списка: фильтр, поиск, сортировка, удаление
    public static class ProductHelper
    {
        public static List<Product> GetProducts(string search, string manufacturer, string sort, bool desc)
        {
            List<Product> list = Program.Db.Product.ToList();
            if (manufacturer != "Все производители")
                list = list.Where(p => p.Manufacturer != null && p.Manufacturer.Name == manufacturer).ToList();
            if (!string.IsNullOrEmpty(search))
                list = list.Where(p => p.Title.Contains(search) || (p.Description ?? "").Contains(search)).ToList();
            if (sort == "Название")
                list = desc ? list.OrderByDescending(p => p.Title).ToList() : list.OrderBy(p => p.Title).ToList();
            if (sort == "Стоимость")
                list = desc ? list.OrderByDescending(p => p.Cost).ToList() : list.OrderBy(p => p.Cost).ToList();
            return list;
        }

        public static void DeleteProduct(int id)
        {
            Product p = Program.Db.Product.Find(id);
            if (MessageBox.Show("Удалить товар \"" + p.Title + "\"?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            if (p.ProductSale.Count > 0)
            { MessageBox.Show("Нельзя удалить: есть данные о продажах товара."); return; }
            p.Product1.Clear();
            p.Product2.Clear();
            Program.Db.Product.Remove(p);
            try { Program.Db.SaveChanges(); }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }
    }
}