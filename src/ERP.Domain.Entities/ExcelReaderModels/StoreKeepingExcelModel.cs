using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities
{
    public class StoreKeepingExcelModel
    {
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public double StoreKeepingQty { get; set; }
        public string LotNo { get; set; }
        public double Rate { get; set; }
        public string RMCode { get; set; }
        public string SupplierName { get; set; }
        public string Rack { get; set; }
    }
}
