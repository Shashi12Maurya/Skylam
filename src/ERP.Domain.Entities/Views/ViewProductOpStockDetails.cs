using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductOpStockDetails
    {
        public long ProductOpStockId { get; set; }
        public long ProductId { get; set; }
        public long RackId { get; set; }
        public string QRCode { get; set; }
        public DateTime ProductOpStockEntryDate { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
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
        public string ProductSizeName { get; set; }
        public int Verify { get; set; }
        public int Quantity { get; set; }
        public string BatchNo { get; set; }

        public string GradeCode { get; set; }
        public string PRDQR { get; set; }
        public string Presss { get; set; }
        public string LoadId { get; set; }
        public int Delite { get; set; }
        public int SNo { get; set; }
        public string Reason { get; set; }
        public int QRDispatchStatus { get; set; }
        public int VerifiedBy { get; set; }
        public DateTime VerifiedDate { get; set; }
        public long ErrorCodeId { get; set; }
        public long BatchSNo { get; set; }
        public string BatchPrefix { get; set; }
        public long PRDId { get; set; }
        public int SourceOfQR { get; set; }
        public string VerifiedName { get; set; }
        public long ProductionPlanChildId { get; set; }
    }
}
