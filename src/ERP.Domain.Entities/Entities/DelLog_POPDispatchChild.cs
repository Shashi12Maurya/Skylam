using System;

namespace ERP.Domain.Entities
{
    public class DelLog_POPDispatchChild
    {
        public long POPDispatchChildId { get; set; }
        public long POPDispatchMasterId { get; set; }
        public string QRCode { get; set; }
        public int Quantity { get; set; }
        public DateTime QRScanDateTime { get; set; }
        public string GradeCode { get; set; }
        public long ProductId { get; set; }
        public int ScanUserId { get; set; }

        // Log-specific fields
        public int DelUserId { get; set; }
        public DateTime DelDate { get; set; }
    }

}
