using System;

namespace ERP.Domain.Entities
{
    public partial class ViewGradeChangeLog
    {
        public long GradeChangeLogId { get; set; }
        public string QRCode { get; set; }
        public string OldGradeCode { get; set; }
        public string NewGradeCode { get; set; }
        public DateTime GradeUpdateTime { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public long FitemId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
       
    }
}
