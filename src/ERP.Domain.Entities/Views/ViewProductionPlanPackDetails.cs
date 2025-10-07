using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductionPlanPackDetails
    {
        public long PackMasterId { get; set; }
        public long PackChildId { get; set; }
        public string PackName { get; set; }
        public long RitemId { get; set; }
        public string RawMaterialName { get; set; }
        public double RawMaterialQty { get; set; }
        public int UserID { get; set; }
        public string RawMaterialCode { get; set; }
        public string Remarks { get; set; }
        public long SNo { get; set; }
        public long ProductionPlanChildId { get; set; }
        public int DayLite { get; set; }
        public long PlanChildSNo { get; set; }
        public int PlanQty { get; set; }
        public long DayLiteId { get; set; }
        public double RequiredRM { get; set; }
        public long PressId { get; set; }
        public string PressName { get; set; }
        public int ProductionSideId { get; set; }
        public string ProductionSideName { get; set; }
        public long LoadNo { get; set; }
        public DateTime PlanDate { get; set; }
        public long PRDId { get; set; }
        public long ProductionPlanId { get; set; }
        public string PRDPackFinishName { get; set; }
        public string PRDThickness { get; set; }

    }
}
