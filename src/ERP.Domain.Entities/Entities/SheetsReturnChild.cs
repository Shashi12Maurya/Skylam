using System;

namespace ERP.Domain.Entities
{
    public partial class SheetsReturnChild
    {
        public long SheetsReturnChildId { get; set; }
        public long SheetsReturnId { get; set; }
        public string QRCode { get; set; }
        public string GradeCode { get; set; }
        public int Quantity { get; set; }
        public DateTime QRScanDateTime { get; set; }
        public long ProductId { get; set; }
        public long OrderMasterId { get; set; }
        public int ScanUserId { get; set; }
        public int GeneratedQR { get; set; } //for Generated QR = 1 AND for old QR =0
        public virtual SheetsReturnMaster SheetsReturnMaster { get; set; }
    }

}
