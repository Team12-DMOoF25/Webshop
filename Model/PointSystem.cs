using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseWebshop.Model
{
    public class PointSystem
    {
        public int PointID { get; set; } // Primær nøgle 
        public int OrderID { get; set; } // Fremmed nøgle
        public int PointTransactio { get; set; }
        public int PointBalance { get; set; }
    }
}
