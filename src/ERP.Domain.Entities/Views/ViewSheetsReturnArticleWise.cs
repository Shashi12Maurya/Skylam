using System;

namespace ERP.Domain.Entities
{
    public partial class ViewSheetsReturnArticleWise
    {
        public long SheetsReturnChildId { get; set; }
        public long SheetsReturnId { get; set; }
        public int Qty { get; set; }
        public DateTime QRScanDateTime { get; set; }
        public long ProductId { get; set; }
        public long OrderMasterId { get; set; }
        public int ScanUserId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string ScanUserName { get; set; }
        public string SheetsReturnNo { get; set; }
        public string RefNo { get; set; }
        public long BuyerId { get; set; }
        public string BuyerName { get; set; }

        public DateTime SheetsReturnDate { get; set; }
    }
}
