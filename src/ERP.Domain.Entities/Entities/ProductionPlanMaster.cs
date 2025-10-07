using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class ProductionPlanMaster
    {
        public long ProductionPlanId { get; set; }
        public long PressId { get; set; }
        public int ProductionSideId { get; set; }
        public long LoadNo { get; set; }
        public string Remarks { get; set; }
        public DateTime PlanDate { get; set; }
        public long PRDId { get; set; }
        public int PlanBy { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public int TotalPlanQty { get; set; }
        public long ShiftId { get; set; }
        public int ApprovedBy { get; set; }
        public int ApproveStatus { get; set; }
        public DateTime ApproveDate { get; set; }
        public string BatchNo { get; set; }
        public virtual ICollection<ProductionPlanChild> ProductionPlanChild { get; set; }
    }
}
