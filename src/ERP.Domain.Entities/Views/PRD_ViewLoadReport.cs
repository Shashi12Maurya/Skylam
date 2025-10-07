using System;

namespace ERP.Domain.Entities
{
    public partial class PRD_ViewLoadReport
    {
        public long PRDId { get; set; }
        public long ProductionPlanId { get; set; }
        public string ProductionSideName { get; set; }
        public long LoadNo { get; set; }
        public int TotalPlanQty { get; set; }
        public string PressName { get; set; }
        public DateTime PlanDate { get; set; }
        public string CName { get; set; }
        public string AddressOffice { get; set; }
    }
}
