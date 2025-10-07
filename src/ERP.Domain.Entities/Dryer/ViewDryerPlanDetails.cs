using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDryerPlanDetails
    {
        public string MasterCode { get; set; }
        public long DryerPlanMasterId { get; set; }
        public string DryerPlanNo { get; set; }
        public double PlanQty { get; set; } 
        public long DryerPlanChildId { get; set; }
        public int RCId { get; set; }
        public string RCName { get; set; }
        public DateTime DryerPlanDate { get; set; }
	}
}
