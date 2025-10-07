using System;
namespace ERP.Domain.Entities
{    
    public class PRDItemWiseReport
    {
        public long PRDId { get; set; }
        public DateTime PlanDate { get; set; }
        public string PressName { get; set; }
        public long LoadNo { get; set; }
        public string ProductionSideName { get; set; }
        public int PlanQty { get; set; }
        public string OrderNo { get; set; }
        public string Code { get; set; }
    }
}