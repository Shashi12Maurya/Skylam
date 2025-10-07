using System;

namespace ERP.Domain.Entities
{
    public partial class TblDryerDailyEntryChild
    {
        public long DryerDailyEnteryChildId { get; set; }
        public string MasterCode { get; set; } 
        public double NoOfSheets { get; set; }
        public string Remarks { get; set; }
        public long DryerDailyEnteryMasterId { get; set; }
        public virtual TblDryerDailyEntryMaster TblDryerDailyEntryMaster { get; set; }
        public long OrderID { get; set; }
        public long ItemID { get; set; }
        public long DryerPlanChildId { get; set; }
        public string Roll { get; set; }
        public long RackID { get; set; }
        public int RCId { get; set; }

    }
}
