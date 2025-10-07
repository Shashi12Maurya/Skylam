using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class WorkPlanMaster
    {
        public long PlanId { get; set; }
        public DateTime PlanDate { get; set; }
        public string PlanNo { get; set; }
        public int PlanSNo { get; set; }
        public long ProductCategoryID { get; set; }
        public int MonthId { get; set; }
        public int YearId { get; set; }
        public int TotalPlanQty { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public virtual ICollection<WorkPlanChild> WorkPlanChild { get; set; }
    }
}
