using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDispatchQR
    {
        public long DispatchMasterId { get; set; }
        public string QRCode { get; set; }
        public int Quantity { get; set; }
        public DateTime QRScanDateTime { get; set; }       
        public long ProductId { get; set; }
        public string Code { get; set; }
        public string GradeCode { get; set; }
        public int ScanUserId { get; set; }
        public string UserName { get; set; }
        public long DispatchChildId { get; set; }
        public string DispatchNo { get; set; }

    }
}
