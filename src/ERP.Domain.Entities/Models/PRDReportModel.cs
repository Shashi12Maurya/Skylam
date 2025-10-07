using System;
namespace ERP.Domain.Entities.PRDEntites
{
    public class PRDReportModel
    {
        public string BrandName { get; set; }
        public string FinishName { get; set; }
        public string THName { get; set; }
        public int PlanQty { get; set; }
    }

    public class PRDItemWiseReportModel
    {
        public long PRDId { get; set; }
        public DateTime PlanDate { get; set; }
        public string PressName { get; set; }
        public long LoadNo { get; set; }
        public string ProductionSideName { get; set; }
        public string OrderNo { get; set; }
        public string Code { get; set; }
        public int PlanQty { get; set; }
        public string THName { get; set; }
    }
}
