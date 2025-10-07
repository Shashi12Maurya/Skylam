using System;

namespace ERP.Domain.Entities
{
    public partial class ViewPOPDispatchQR
    {
        public long POPDispatchMasterId { get; set; }
        public string QRCode { get; set; }
        public int Quantity { get; set; }
        public DateTime QRScanDateTime { get; set; }       
        public long ProductId { get; set; }
        public string Code { get; set; }
        public string GradeCode { get; set; }
        public int ScanUserId { get; set; }
        public string UserName { get; set; }
        public long POPDispatchChildId { get; set; }
        public string POPDispatchNo { get; set; }

    }
}
