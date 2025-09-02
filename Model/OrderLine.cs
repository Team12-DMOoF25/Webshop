using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseWebshop.Model
{
    public class OrderLine
    {
        public int ProductID { get; set; } // Composite Primary Key FK1
        public int OrderID { get; set; }   // Composite Primary Key FK2
        public int Amount { get; set; }
        public int OrderLineStatusID { get; set; } // Fremmed nøgle
    }
}
