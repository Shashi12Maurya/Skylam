using System;

namespace ERP.Domain.Entities
{
    public partial class ViewSalesOrderPendingReport
    {
        public long OrderMasterID { get; set; }
        public string OrderNo { get; set; }
        public string BuyerName { get; set; }
        public int TotalOrderQty { get; set; }
        public int TotalDispatchQty { get; set; }
        public int RemainingQty { get; set; }
        public string MFName { get; set; }
        public long BuyerId { get; set; }
        public DateTime OrderDate { get; set; }
        public string DispatchDate { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public int FinishId { get; set; }
        public int SalesPersonId { get; set; }
        public string EmployeeName { get; set; }
        
    }
}
