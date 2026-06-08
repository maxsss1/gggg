using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace trenirovka.Models
{
    public class Product
    {
        public int ProductID { get; set; }

        public string ProductName { get; set; }

        public string Category { get; set; }

        public string Description { get; set; }

        public string Manufacturer { get; set; }

        public int SupplierID { get; set; }

        public Supplier Supplier { get; set; }

        public string Unit { get; set; }

        public decimal Price { get; set; }

        public string Discount { get; set; }

        public string QuantityInStock { get; set; }

        public string ImagePath { get; set; }

        public ICollection<Order> Orders { get; set; }
    }
}
