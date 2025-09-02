using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseWebshop.Model
{
    public class Payment
    {
        public int PaymentID { get; set; } // Primær nøgle
        public int OrderID { get; set; } // Fremmed nøgle
        public int PaymentMethodID { get; set; } // Fremmed nøgle
    }
}
