using System;

namespace ERP.Domain.Entities
{
    public partial class ViewIssueComponentToNickelMaster
    {
        public long CompToNickelID { get; set; }
        public string CompToNickelNo { get; set; }
        public long CompToNickelSNo { get; set; }
        public DateTime CompToNickelDate { get; set; }
        public long BranchId { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public string IssueTo { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public long FromDepartmentID { get; set; }
        public string DepartmentName { get; set; }
        public long ToDepartmentID { get; set; }
        public string ToDepartment { get; set; }
        public int FromStoreID { get; set; }
        public string StoreName { get; set; }
        public int ToStoreID { get; set; }
        public string ToStore { get; set; }
    }
}
