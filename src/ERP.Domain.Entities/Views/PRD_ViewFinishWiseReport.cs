using System;

namespace ERP.Domain.Entities
{
    public partial class PRD_ViewFinishWiseReport
    {
        public long MasterFinishId { get; set; }
        public string MFName { get; set; }
        public string MasterFinishName { get; set; }
        public int NoOfPlate { get; set; }
        public int PlanQty { get; set; }
        public int MFID { get; set; }
        public DateTime PlanDate { get; set; }
        public string CName { get; set; }
        public string AddressOffice { get; set; }
    }
}
