using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseWebshop.Model
{
    public class ShippingAdress
    {
        public int ShippingID { get; set; } // Primær nøgle
        public string StreetName { get; set; }
        public int HouseNumber  { get; set; }
        public int ZipCode { get; set; } // Fremmed nøgle
    }
}
