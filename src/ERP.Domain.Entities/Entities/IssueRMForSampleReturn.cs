using System;

namespace ERP.Domain.Entities
{
    public partial class IssueRMForSampleReturn
    {
        public long IssueRMForSampleReturnID { get; set; }
        public long IssueRMSampleChildId { get; set; }
        public long FitemID { get; set; }
        public long RitemID { get; set; }
        public long SupplierID { get; set; }
        public long RackID { get; set; }
        public double Quantity { get; set; }
        public string Unit { get; set; }
        public DateTime ReturnDate { get; set; }
        public string LotNo { get; set; }
        public double Rate { get; set; }
        public double ReturnQty { get; set; }
        public double Amount { get; set; }
        public int UserID { get; set; }

    }
}
