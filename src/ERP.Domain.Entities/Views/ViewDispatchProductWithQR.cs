using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDispatchProductWithQR
    {
        public long DispatchMasterId { get; set; }
        public int Quantity { get; set; }
        public long FitemId { get; set; }
        public string Code { get; set; }
        public string GradeCode { get; set; } 
        public int DispatchCompleteStatus { get; set; } 
        public long OrderMasterId { get; set; } 
        public string DispatchNo { get; set; } 
        public long DispatchChildId { get; set; }
        public string QRCode { get; set; } 
        public DateTime QRScanDateTime { get; set; } 
    }
}
