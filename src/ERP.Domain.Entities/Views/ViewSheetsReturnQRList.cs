using System;

namespace ERP.Domain.Entities
{
    public partial class ViewSheetsReturnQRList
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
        public string Name { get; set; }
        public string Code { get; set; }
        public string ScanUserName { get; set; }
        public string SheetsReturnNo { get; set; }
        public string RefNo { get; set; }

    }
}
