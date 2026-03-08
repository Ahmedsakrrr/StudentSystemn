using System;
using System.Collections.Generic;
using System.Text;

namespace SalesDatabase.SalesDatabase.Models
{
    internal class Product
    {
       
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public double Quantity { get; set; }
        public ICollection<Sale> Sales { get; set; }
    }
}
