using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDryerDailyEntryMasterList
    {
        public long DryerDailyEnteryMasterId { get; set; }
        public string DryerEnteryNo { get; set; }
        public DateTime DryerDailyEnteryDate { get; set; }
        public int SNo { get; set; }
        public string Remark {  get; set; }
        public long DryerPlanMasterId { get; set; }
        public string DryerPlanNo { get; set; }
        public string ShiftName { get; set; }
        public double TotalNoOfSheets { get; set; }
        public int ShiftId { get; set; }
        public int DryerTypeId { get; set; }
        public string DryerType { get; set; }
    }
}
