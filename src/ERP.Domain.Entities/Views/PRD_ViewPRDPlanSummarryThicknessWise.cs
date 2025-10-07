using System;

namespace ERP.Domain.Entities
{
    public partial class PRD_ViewPRDPlanSummarryThicknessWise
    {
        public int NoOfPlate { get; set; }
        public int PlanQty { get; set; }
        public int BrandId { get; set; }
        public int ThicknessId { get; set; }
        public int NoOfLoad { get; set; }
        public DateTime PlanDate { get; set; }
        public string THName { get; set; }
        public string BrandName { get; set; }
       
        public string CName { get; set; }
        public string AddressOffice { get; set; }
        public string AddressWork { get; set; }
    }
}
