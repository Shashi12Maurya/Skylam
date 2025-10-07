using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDispatchDeatils
    {
        public long DispatchMasterId { get; set; }
        public string QRCode { get; set; }
        public long BuyerId { get; set; }
        public string BuyerName { get; set; }
        public string DispatchNo { get; set; }
        public DateTime DispatchDate { get; set; }
        public DateTime QRScanDateTime { get; set; }
        public DateTime DispatchCompleteDate { get; set; }
        public int DispatchCompleteStatus { get; set; }
        public string ScanUser { get; set; }

    }
}
