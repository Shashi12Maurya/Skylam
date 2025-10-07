using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductOPStockSummary
    {
        public long ProductId { get; set; }
        public long RackId { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string RackNo { get; set; }
        public long RackSNo { get; set; }
        public long StoreId { get; set; }
        public string StoreName { get; set; }
        public string UserName { get; set; }
        public long MasterBelongTo { get; set; }
        public long BelongTo { get; set; }
        public string ProductCategoryName { get; set; }
        public string ProductShortCode { get; set; }
        public string ProductSubCategoryName { get; set; }
        public int SizeId { get; set; }
        public int Verify { get; set; }
        public int Quantity { get; set; }
        public string BatchNo { get; set; }
        public DateTime ProductOpStockEntryDate { get; set; }
        public double MRP { get; set; }
        public double StockValue { get; set; }
        public string GradeCode { get; set; }
        public string LoadId { get; set; }
        public int BrandId { get; set; }
        public int FinishId { get; set; }
        public string MFName { get; set; }
        public string BrandName { get; set; }
        public double CostPrice { get; set; }
        public int ProductStatusId { get; set; }
        public string ProductStatusName { get; set; }
        public int ThicknessId { get; set; }
        public string THName { get; set; }
        public string ItemCode { get; set; }
        public string MasterFinish { get; set; }
        public int IsPromotionalItem { set; get; }
    }
}
