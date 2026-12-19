using System;
using System.Collections.Generic;
using System.Text;

namespace SalonKrasotyApp.ModelEF
{
    public class Manufacturer
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public DateTime? StartDate { get; set; }
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}