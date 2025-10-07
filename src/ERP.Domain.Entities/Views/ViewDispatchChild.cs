using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDispatchChild
    {

        public long DispatchChildId { get; set; }
        public long DispatchMasterId { get; set; }
        public string QRCode { get; set; }
        public int Quantity { get; set; }
        public DateTime QRScanDateTime { get; set; }
        public virtual DispatchMaster DispatchMaster { get; set; }
        public long ProductId { get; set; }
        public string GradeCode { get; set; }
        public long OrderMasterId { get; set; }
        public int ScanUserId { get; set; }
        public long BuyerId { get; set; }
        public string DispatchNo { get; set; }
        public int DispatchCompleteStatus { get; set; }

    }
}
