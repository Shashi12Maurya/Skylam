using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class RequestRMIssue
    {
        public long ReqRMIssueId { get; set; }
        public long ReqRMIssueSNo { get; set; }
        public string ReqRMIssueNo { get; set; }
        public DateTime ReqRMIssueDate { get; set; }
        public long ReqRMId { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public long DepartmentId { get; set; }
        public string IssueTo { get; set; }
        public int IssueType { get; set; }
        public long BranchId { get; set; }
        public int StoreId { set; get; }
        public long ShiftId { get; set; }
        public virtual ICollection<RequestRMIssueChild> RequestRMIssueChild { get; set; }
    }
}
