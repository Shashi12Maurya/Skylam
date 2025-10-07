using System;

namespace ERP.Domain.Entities
{
    public partial class UserBranch
    {
        public long UserBranchID { get; set; }
        public long BranchID { get; set; }
        public DateTime EntryDate { get; set; }
        public int UserId { get; set; }
        public virtual UserDetails UserDetails { get; set; }

    }
}
