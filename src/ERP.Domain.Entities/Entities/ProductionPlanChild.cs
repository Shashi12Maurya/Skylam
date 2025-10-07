using System;

namespace ERP.Domain.Entities
{
    public partial class ProductionPlanChild
    {
        public long ProductionPlanChildId { get; set; }
        public long ProductionPlanId { get; set; }
        public long DayLiteId { get; set; }
        public long ProductId { get; set; }
        public long MasterFinishId { get; set; }
        public int ThicknessId { get; set; }
        public int PlanQty { get; set; }
        public long OrderId { get; set; }
        public long SNo { get; set; }
        public int TissueOrBarrierId { get; set; }
        public int RangeId { get; set; }
        public int RCId { get; set; }
        public string QCGrade { get; set; }
        public int ErrorCodeId { get; set; }
        public int NoOfPlate { get; set; }
        public int RunningDayLiteId { get; set; }
        public DateTime ChildEntryDate { get; set; }
        public virtual ProductionPlanMaster ProductionPlanMaster { get; set; }
    }
}
