using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDryerDailyEntryDetails
	{
        public long DryerDailyEnteryMasterId { get; set; }
        public string DryerEnteryNo { get; set; }
        public DateTime DryerDailyEnteryDate { get; set; }
        public string MasterCode { get; set; }
        public double NoOfSheets { get; set; }
        public int SNo { get; set; }
        public long DryerDailyEnteryChildId { get; set; }  
        public string Remarks {  get; set; }
        public long DryerPlanMasterId { get; set; }
        public string DryerPlanNo { get; set; }
        public long DryerPlanChildId { get; set; }
        public double PlanQty { get; set; }
        public int RCId { get; set; }
        public string RCName { get; set; }
        public string ShiftName { get; set; }
        public int ShiftId { get; set; }
        public int DryerTypeId { get; set; }
        public string DryerType { get; set; }
    }
}
