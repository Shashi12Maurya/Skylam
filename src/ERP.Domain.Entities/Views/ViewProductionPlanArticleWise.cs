using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductionPlanArticleWise
    {
        public long ProductId { get; set; }
        public string ItemCode { get; set; }
        public int PlanQty { get; set; }
        public string Code { get; set; }
        public long LoadNo { get; set; }
        public DateTime PlanDate { get; set; }
        public long PRDId { get; set; }
        public int RCId { get; set; }
        public DateTime ApproveDate { get; set; }
        public int ApproveStatus { get; set; }
        public string RCName { get; set; }
        public long ProductionPlanId { get; set; }
    }
}
