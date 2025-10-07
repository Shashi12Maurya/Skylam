using System;

namespace ERP.Domain.Entities
{
    public partial class DailyKitPRDChild
    {
        public long DailyKitPRDChildID { get; set; }
        public long DailyKitPRDMasterID { get; set; }
        public long FItemId { set; get; }
        public int Qty { set; get; }
        public int UseQty { set; get; }
        public int SNo { get; set; }
        public virtual DailyKitPRDMaster DailyKitPRDMaster { get; set; }
    }
}
