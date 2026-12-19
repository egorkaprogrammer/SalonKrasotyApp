using System;
using System.Collections.Generic;
using System.Text;

namespace SalonKrasotyApp.ModelEF
{
    public class Product
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public decimal Cost { get; set; }
        public string Description { get; set; }
        public string MainImagePath { get; set; }
        public bool IsActive { get; set; }
        public int? ManufacturerID { get; set; }

        public virtual Manufacturer Manufacturer { get; set; }
        public virtual ICollection<ProductSale> ProductSale { get; set; } = new List<ProductSale>();
        public virtual ICollection<Product> Product1 { get; set; } = new List<Product>(); // рекомендуемые им
        public virtual ICollection<Product> Product2 { get; set; } = new List<Product>(); // рекомендуют его
    }
}