using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class IssueRMForSampleMaster
    {
        public long IssueRMSampleMasterId { get; set; }
        public long FitemId { get; set; }
        public string IssueRMSampleNo { get; set; }
        public int IssueRMSampleSerialNo { get; set; }
        public DateTime IssueRMSampleDate { get; set; }
        public string IssueRMSampleTo { get; set; }
        public string SessionYear { get; set; }
        public int? UserId { get; set; }
        public DateTime EntryDate { get; set; }
        public long BranchId { get; set; }

        public virtual ICollection<IssueRMForSampleChild> IssueRMForSampleChild { get; set; }
    }
}
