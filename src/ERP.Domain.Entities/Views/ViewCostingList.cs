using System;

namespace ERP.Domain.Entities
{
    // ViewProduct
    public class ViewCostingList
    {
        public long CostingID { get; set; }
        public int UserID { get; set; }
        public DateTime CreationDate { get; set; }
        public string Code { get; set; }
        public string ProductSubCategoryName { get; set; }
        public long ProductSubCategoryID { get; set; }
        public string ProductCategoryName { get; set; }
        public long ProductCategoryID { get; set; }
        public string PhotoPath { get; set; }
        public string CLName { get; set; }
        public string ProductSizeName { get; set; }
        public string BuyerCode { get; set; }
        public long BuyerId { get; set; }
        public DateTime UpdationDate { get; set; }
        public int MatReviewedStatus { get; set; }
        public DateTime MatReviewedDate { get; set; }
        public int MatReviewedUserId { get; set; }
        public string UserName { get; set; }
    }
}
