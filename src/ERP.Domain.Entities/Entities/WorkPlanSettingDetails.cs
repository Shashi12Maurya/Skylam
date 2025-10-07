using System;

namespace ERP.Domain.Entities
{
    public partial class WorkPlanSettingDetails
    {
        public int WorkPlanSettingId { get; set; }
        public string Prefix { get; set; }
        public int NoofDigits { get; set; }
        public int MaxNoofItems { get; set; }
        public DateTime EntryDate { get; set; }
    }
}
