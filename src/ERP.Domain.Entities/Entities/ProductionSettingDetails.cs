using System;

namespace ERP.Domain.Entities
{
    public partial class ProductionSettingDetails
    {
        public int ProductionSettingID { get; set; }
        public double LabourCharge { get; set; }
        public string Remark { get; set; }
        public DateTime EntryDate { get; set; }
        public int UserID { get; set; }
        public string SessionYear { get; set; }
    }
}
