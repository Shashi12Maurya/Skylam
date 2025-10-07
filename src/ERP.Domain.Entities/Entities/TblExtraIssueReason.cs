using System;

namespace ERP.Domain.Entities
{
    public partial class TblExtraIssueReason
    {
        public int ExtraIssueReasonId { get; set; }
        public string ExtraIssueReasonName { get; set; }
        public DateTime? EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int? UserId { get; set; }
    }
}
