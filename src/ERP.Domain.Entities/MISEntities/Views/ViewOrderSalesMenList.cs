using System;

namespace ERP.Domain.Entities
{
    public class ViewOrderSalesMenList
    {
        public long OrderMasterID { get; set; }
        public string OrderNo { get; set; }
        public long BuyerId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int TotalQty { get; set; }
        public double TotalAmount { get; set; }
        public string BuyerName { get; set; }
        public string BuyerCode { get; set; } 
        public DateTime MyDeliveryDate { get; set; } 
        public long FactoryId { get; set; }
        public string FactoryName { get; set; }
        public string BuyerMobileNo { get; set; }
        public int SalesPersonId { get; set; }
        public string SalesPersonName { get; set; }
        public int IsApproved { get; set; }
        public int ApprovedBy { get; set; }
        public DateTime ApprovedDate { get; set; }
        public string DispatchNo { get; set; }
        public DateTime DispatchDate { get; set; }
        public int DispatchCompleteStatus { get; set; }
        public DateTime DispatchCompleteDate { get; set; }
    }
}
