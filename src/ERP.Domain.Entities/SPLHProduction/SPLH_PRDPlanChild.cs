using System;

namespace ERP.Domain.Entities
{
    public partial class SPLH_PRDPlanChild
    {
        public long PRDPlanChildID { get; set; }
        public long PRDPlanMasterID { get; set; }
        public long FItemId { set; get; }
        public int NoofRole { set; get; }
        public int NoofQR { set; get; }
        public long RItem_ID { set; get; }

        public int SNo { get; set; }
        public virtual SPLH_PRDPlanMaster SPLH_PRDPlanMaster { get; set; }
    }
}
