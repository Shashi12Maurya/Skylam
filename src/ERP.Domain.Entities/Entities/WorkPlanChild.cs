namespace ERP.Domain.Entities
{
    public partial class WorkPlanChild
    {
        public long PlanChildId { get; set; }
        public long PlanId { get; set; }
        public long FitemId { get; set; }
        public int PlanQty { get; set; }
        public int SNo { get; set; }
        public virtual WorkPlanMaster WorkPlanMaster { get; set; }
    }
}
