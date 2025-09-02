using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseWebshop.Model
{
    public class Product
    {
        public int ProductId { get; set; } // Primær nøgle
        public int CategoryID { get; set; } // Fremmed nøgle
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public double Price { get; set; }
        public int Stock {  get; set; }
        public string PathToImage { get; set; }
    }
}
