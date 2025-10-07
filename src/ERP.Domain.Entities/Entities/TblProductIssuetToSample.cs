using System;

namespace ERP.Domain.Entities
{
    public partial class TblProductIssuetToSample
    {
        public long ProductIssuetToSampleId { get; set; }
        public DateTime ProductIssuetToSampleDate { get; set; }
        public string ToName { get; set; }
        public string Remark { get; set; }
        public string QRCode { get; set; }
        public long ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public string GradeCode { get; set; }
        public int IssueType { get; set; }
    }
}
