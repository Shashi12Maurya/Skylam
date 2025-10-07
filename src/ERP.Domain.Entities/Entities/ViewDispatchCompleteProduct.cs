using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDispatchCompleteProduct
    {
        public string Code { get; set; } 
        public string ProductCategoryName { get; set; } 
        public string ProductSubCategoryName { get; set; } 
        public int TotalDispatchedQuantity { get; set; }
        public long BelongTo { get; set; }
        public long ProductCategoryID { get; set; }
        public long ProductId { get; set; }
    }
}
