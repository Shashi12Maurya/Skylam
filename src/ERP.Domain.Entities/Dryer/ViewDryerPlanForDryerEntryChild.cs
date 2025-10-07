using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDryerPlanForDryerEntryChild
    {
        public long DryerPlanChildId { get; set; }        
        public long DryerPlanMasterId { get; set; }        
        public double BalForDryerEntryChild { get; set; }
        public double PlanQty { get; set; }
        public int RCId { get; set; }
        public string RCName { get; set; }
        public string MasterCode { get; set; }
        public string DryerPlanNo { get; set; }
        public int DryerTypeId { get; set; }
        public string DryerType { get; set; }

    }
}
