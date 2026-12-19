using System;
using System.Collections.Generic;
using System.Text;

namespace SalonKrasotyApp.ModelEF
{
    public class ProductSale
    {
        public int ID { get; set; }
        public DateTime SaleDate { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public int? ClientServiceID { get; set; }
        public virtual Product Product { get; set; }
    }
}