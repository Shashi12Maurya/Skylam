using System;

namespace ERP.Domain.Entities
{
    public partial class ProductionQCVerifyLog
    {
        public long QCVerifyLogId { get; set; }
        public long QCVerifyMasterId { get; set; }
        public string QRCode { get; set; }
        public long ErrorCodeId { get; set; }
        public string GradeCode { get; set; } 
        public DateTime QRCodeDeleteDateTime { get; set; }
        public int UserId { get; set; }
    }
}
