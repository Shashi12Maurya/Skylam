using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class SPLH_PRDPlanMaster
    {
        public long PRDPlanMasterID { get; set; }
        public long PressMasterId { get; set; }
        public string PlanNo { get; set; }
        public DateTime PlanDate { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public DateTime EntryDate { get; set; }
        public virtual ICollection<SPLH_PRDPlanChild> SPLH_PRDPlanChild { get; set; }
        public int SNo { get; set; }
        public string Remark { get; set; }
        public string PlanName { get; set; }
        public int ApprovedBy { get; set; }
        public int ApproveStatus { get; set; }
        public DateTime ApproveDate { get; set; }
    }
}
