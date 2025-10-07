using System;
namespace ERP.Domain.Entities
{
    public partial class ViewProductionSettingLog
    {
        public int ProductionSettingLogID { get; set; }
        public double NewLabourCharge { get; set; }
        public double PreviousLabourCharge { get; set; }
        public DateTime EntryDate { get; set; }
        public string Remark { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; }
    }
}
