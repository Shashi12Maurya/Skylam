using System;

namespace ERP.Domain.Entities
{
    public partial class RMStockAsOnDate
    {
        public long RitemID { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Full_Name { get; set; }
        public double CurrentStock { get; set; }
        public double StockAmount { get; set; }
        public DateTime ToDate { get; set; }
    }
}
