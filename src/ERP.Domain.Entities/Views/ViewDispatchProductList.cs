using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDispatchProductList
    {
        public long DispatchMasterId { get; set; }
        public long BuyerId { get; set; }
        public string OrderNo { get; set; }
        public string DispatchNo { get; set; }
        public DateTime DispatchDate { get; set; }
        public int DispatchCompleteStatus { get; set; }
        public int UserId { get; set; }
        public int Quantity { get; set; }
        public long FitemId { get; set; }
        public string Code { get; set; }
        public string BuyerName { get; set; }
        public string GradeCode { get; set; }
        public int FinishId { get; set; }
        public string MFName { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public long MasterBelongTo { get; set; }
        public long BelongTo { get; set; }
        public string ProductCategoryName { get; set; }
        public string ProductSubCategoryName { get; set; }
        public string Texture { get; set; }
        public int ProductStatusId { get; set; }
        public int ThicknessId { get; set; }
        public string ProductStatusName { get; set; }
        public string THName { get; set; }        
        public string MasterFinish { get; set; }
        public string ItemCode { get; set; }
        public DateTime DispatchCompleteDate { get; set; }
        public long OrderMasterId { get; set; }
    }
}