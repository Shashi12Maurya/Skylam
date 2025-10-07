using System;

namespace ERP.Domain.Entities
{
    public class ViewProductStockThicknessWise
    {
        public string Thickness { get; set; }
        public int ThicknessId { get; set; }
        public string GradeCode { get; set; }
        public Int64 CurrentStock { get; set; }
        public double StockValue { get; set; }

    }
}
