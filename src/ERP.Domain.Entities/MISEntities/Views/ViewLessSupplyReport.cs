using System;

namespace ERP.Domain.Entities
{
    public partial class ViewLessSupplyReport
    {
        public long OrderMasterID { get; set; }
        public string OrderNo { get; set; }
        public string BuyerName { get; set; }
        public long FitemId { get; set; }
        public int OrderQty { get; set; }
        public int ScanQty { get; set; }
        public string Code { get; set; }
        public double Price { get; set; }
        public string MasterFinish { get; set; }
        public long BuyerId { get; set; }
        public string MasterCode { get; set; }
        public DateTime OrderDate { get; set; }
        public long ProductSubCategoryId { get; set; }
        public string ProductCategoryName { get; set; }
        public long ProductCategoryID { get; set; }
  
        public string ProductSubCategoryName { get; set; }
    }
}
