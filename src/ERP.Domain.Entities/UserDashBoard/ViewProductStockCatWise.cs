using System;

namespace ERP.Domain.Entities
{
    public class ViewProductStockCatWise
    {
        public string ProductCategoryName { get; set; }
        public string ProductSubCategoryName { get; set; }
        public string GradeCode { get; set; }
        public Int64 CurrentStock { get; set; }
        public double StockValue { get; set; }

    }
}
