using System;

namespace ERP.Domain.Entities
{
    public partial class GradeChangeLog
    {
        public long GradeChangeLogId { get; set; }
        public string QRCode { get; set; }
        public long OldRackId { get; set; }
        public long NewRackId { get; set; }
        public string OldGradeCode { get; set; }
        public string NewGradeCode { get; set; }
        public DateTime GradeUpdateTime { get; set; }
        public int UserId { get; set; }
    }
}
