using System;

namespace ERP.Domain.Entities
{
    public partial class ViewBalanceOrderWithStock
    {
        public long FitemId { get; set; }
        public int OrderQty { get; set; }
        public int ScanQty { get; set; }
        public string GradeCode { get; set; }
        public long CurrentStock { get; set; }
        public string Code { get; set; }
        public string ProductSubCategoryName { get; set; }
        public string ProductCategoryName { get; set; }
        public long ProductCategoryID { get; set; }
        public long ProductSubCategoryID { get; set; }
        public long BelongTo { get; set; }
        public int ThicknessId { get; set; }
        public string THName { get; set; }
        public int FinishId { get; set; }
        public string MFName { get; set; }
        public string ItemCode { get; set; }
        public long NumericItemCode { get; set; }
        public long RitemId { get; set; }
        public string RMName { get; set; }
        public string RMCode { get; set; }
        public double RMCurrentStock { get; set; }
        public string ProductColorName { get; set; }
        public int Color { get; set; }

    }
}
