using System;

namespace ERP.Domain.Entities
{
    public partial class IssueRateHistory
    {
        public long IssueRateId { get; set; }
        public long IssueChildID { get; set; }
        public DateTime? ChangeDate { get; set; }
        public double PreviousRate { get; set; }
        public double ChangeRate { get; set; }
        public int? UserId { get; set; }
    }
}
