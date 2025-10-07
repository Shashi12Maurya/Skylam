using System;

namespace ERP.Domain.Entities
{
    public partial class BuyerBranch
    {
        public long BuyerBranchID { get; set; }
        public long BranchID { get; set; }
        public DateTime EntryDate { get; set; }
        public int UserId { get; set; }
        public long BuyerId { get; set; }
        public virtual BuyerDetails BuyerDetails { get; set; }

    }
}
