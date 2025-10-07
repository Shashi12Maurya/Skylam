using System;

namespace ERP.Domain.Entities
{
    public class CategoryWiseQCSummaryForPRDDashBoard
    {
        public long ProductCategoryID { get; set; }       
        public string ProductCategoryName { get; set; }        
        public int CurrentMonthQty { get; set; }        
        public int LastMonthQty { get; set; }        
    }
}
