using System;

namespace ERP.Domain.Entities
{
    public partial class ProductionQCVerifyChild
    {
        public long QCVerifyChildId { get; set; } 
        public long QCVerifyId { get; set; } 
        public string GradeCode { get; set; } 
        public long ErrorCodeId { get; set; } 
        public string QRCode { get; set; } 
        public DateTime QCDateTime { get; set; } 
        public int QCVerifyBy { get; set; }
        public int Quantity { get; set; }
        public long FitemId { get; set; }
        public long OrderMasterId { get; set; }
        public virtual ProductionQCVerifyMaster ProductionQCVerifyMaster { get; set; }
    }
}
