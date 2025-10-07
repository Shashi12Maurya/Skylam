using System;

namespace ERP.Domain.Entities
{
    public partial class CostingSettingDetails
    {
        public long CostingSettingID { get; set; }
        public int SensitiveInformationStatus { get; set; }
        public string Users { get; set; }
        public DateTime EntryDate { get; set; }
        public int UserId { get; set; }
    }
}
