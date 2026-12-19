using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Windows.Media.Imaging;
using SalonKrasotyApp.Helpers;
using SalonKrasotyApp.ModelEF;

namespace SalonKrasotyApp.ViewModels
{
    public class ProductRow
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Manufacturer { get; set; }
        public string Description { get; set; }
        public decimal Cost { get; set; }
        public int AttachedCount { get; set; }
        public decimal SalesSum { get; set; }
        public bool IsActive { get; set; }
        public BitmapImage Picture { get; set; }

        public ProductRow(Product p)
        {
            ID = p.ID;
            Title = p.Title;
            Description = p.Description ?? "";
            Manufacturer = p.Manufacturer == null ? "" : p.Manufacturer.Name;
            Cost = p.Cost;
            AttachedCount = p.Product1.Count;
            IsActive = p.IsActive;
            Picture = ImageHelper.Load(p.MainImagePath);
            DateTime from = DateTime.Today.AddDays(-30);
            int qty = p.ProductSale.Where(s => s.SaleDate >= from && s.SaleDate < DateTime.Today).Sum(s => s.Quantity);
            SalesSum = qty * p.Cost;
        }
    }
}