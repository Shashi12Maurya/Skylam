using System;

namespace ERP.Domain.Entities
{
    public partial class ViewPOPStock
    {
        public long FitemId { get; set; }
        public string Code { get; set; }
        public long ProductSubCategoryID { get; set; }
        public string ProductSubCategoryName { get; set; }
        public long ProductCategoryID { get; set; }
        public string ProductCategoryName { get; set; }
        public double GRNQty { get; set; }
        public int POPDispatchQty { get; set; }
        public double POPStock { get; set; }
    }
}
