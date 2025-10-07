using System;

namespace ERP.Domain.Entities
{
    public partial class POPDispatchChild
    {
        public long POPDispatchChildId { get; set; }
        public long POPDispatchMasterId { get; set; }
        public string QRCode { get; set; }
        public int Quantity { get; set; }
        public DateTime QRScanDateTime { get; set; }
        public string GradeCode { get; set; }
        public long ProductId { get; set; }
        public int ScanUserId { get; set; }
        public virtual POPDispatchMaster POPDispatchMaster { get; set; }
    }
}
