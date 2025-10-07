using System;

namespace ERP.Domain.Entities
{
    public class ViewSaleMonthCategoryWise
    {
        public long ProductCategoryID { get; set; }
        public string ProductCategoryName { get; set; }
        public long ProductSubCategoryID { get; set; }
        public string ProductSubCategoryName { get; set; }
        public int MonthId { get; set; }
        public int Quantity { get; set; }
        public int Year { get; set; }
       public string Monthname { get; set; }

    }
}
