using System;

namespace ERP.Domain.Entities
{
    public partial class ProductionQCVerify
    {
        public long QCVerifyId { get; set; } 
        public string GradeCode { get; set; } 
        public long ErrorCodeId { get; set; } 
        public string QRCode { get; set; } 
        public DateTime EntryDate { get; set; } 
        public string SessionYear { get; set; }
        public int UserId { get; set; }
    }
}
