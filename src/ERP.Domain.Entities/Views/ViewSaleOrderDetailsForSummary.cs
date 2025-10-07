using System;

namespace ERP.Domain.Entities
{
    public partial class ViewSaleOrderDetailsForSummary
    {
        public long FitemId { get; set; }
        public string Code { get; set; }
        public long ProductSubCategoryID { get; set; }
        public string ProductSubCategoryName { get; set; }
        public long ProductCategoryID { get; set; }
        public int Qty { get; set; }
        public long OrderMasterID { get; set; }
        public long OrderChildID { get; set; }
        public string PartyCode { get; set; }
        public string Unit { get; set; }
        public string OrderNo { get; set; }
        public long BuyerId { get; set; }
        public DateTime OrderDate { get; set; }
        public string BuyerName { get; set; }
        public string Thickness { get; set; }
        public string GradeCode { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public int ProductStatusId { get; set; }
        public int IsApproved { get; set; }
        public DateTime ApprovedDate { get; set; }
        public int FinishId { get; set; }
        public string MFName { get; set; }
        public string MasterFinish { get; set; }
        public int ThicknessId { get; set; }
        public string THName { get; set; }
        public string Texture { get; set; }
    }
}
