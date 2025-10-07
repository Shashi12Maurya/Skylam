using System;

namespace ERP.Domain.Entities
{
    public partial class TblIssueComponentToNickelChild
    {
        public long CompToNickelChildID { get; set; }
        public long CompToNickelID { get; set; }
        public long FitemID { get; set; }
        public int ComponentID { get; set; }
        public int StoreId { get; set; }
        public int Qty { get; set; }
        public double Weight { get; set; }
        public int SNo { get; set; }
        public virtual TblIssueComponentToNickelMaster TblIssueComponentToNickelMaster { get; set; }
    }
}
