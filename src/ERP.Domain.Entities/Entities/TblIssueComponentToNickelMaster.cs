using System;
using System.Collections.Generic;
namespace ERP.Domain.Entities
{
    public partial class TblIssueComponentToNickelMaster
    {
        public long CompToNickelID { get; set; }
        public string CompToNickelNo { get; set; }
        public long CompToNickelSNo { get; set; }
        public DateTime CompToNickelDate { get; set; }
        public long FromDepartmentID { get; set; }
        public long ToDepartmentID { get; set; }
        public long BranchId { get; set; }
        public int FromStoreID { get; set; }
        public int ToStoreID { get; set; }
        public string IssueTo { get; set; }
        public int UserId { get; set; }
        public string SessionYear { get; set; }
        public DateTime EntryDate { get; set; }
        public virtual ICollection<TblIssueComponentToNickelChild> TblIssueComponentToNickelChild { get; set; }
    }
}
