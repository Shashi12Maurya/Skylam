using System;

namespace ERP.Domain.Entities
{
    public partial class ViewPOPDispatchChild
    {

        public long POPDispatchChildId { get; set; }
        public long POPDispatchMasterId { get; set; }
        public string QRCode { get; set; }
        public int Quantity { get; set; }
        public DateTime QRScanDateTime { get; set; }
        public virtual POPDispatchMaster POPDispatchMaster { get; set; }
        public long ProductId { get; set; }
        public string GradeCode { get; set; }
        public int ScanUserId { get; set; }
        public long BuyerId { get; set; }
        public string POPDispatchNo { get; set; }
        public int POPDispatchCompleteStatus { get; set; }

    }
}
