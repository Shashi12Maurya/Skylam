using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities
{
    public class OPStockExcelModel
    {
        public string RM { get; set; }
        public string Supplier { get; set; }
        public string Store { get; set; }
        public string Rack { get; set; }
        public double OPStock { get; set; }
        public string BatchLOT { get; set; }
        public double Rate { get; set; }
        public int UserID { get; set; }
        public String SessionYear { get; set; }
        
    }
}
