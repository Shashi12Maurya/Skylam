using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDryerPlanForDryerEntry
    {
        public long DryerPlanMasterId { get; set; }        
        public string DryerPlanNo { get; set; }
        public double BalForDryerEntry { get; set; }

    }
}
