using System;

namespace ERP.Domain.Entities
{
    public partial class ProductVerify
    {
        public long ProductVerifyId { get; set; } 
        public long FitemId { get; set; } 
        public int IsVerify { get; set; } 
        public int VerifyBy { get; set; } 
        public DateTime VerifyDate { get; set; }
    }
}
