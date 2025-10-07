using System;

namespace ERP.Domain.Entities
{
    public partial class DelLog_ProductionPlan
    {
        public long ProductiondPlanLogId { get; set; } 
        public long ProductionPlanId { get; set; }   
        public DateTime PlanDelDateTime { get; set; } 
        public int UserId { get; set; }
    }
}
