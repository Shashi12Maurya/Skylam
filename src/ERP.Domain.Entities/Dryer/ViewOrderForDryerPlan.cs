using System;

namespace ERP.Domain.Entities
{
    public partial class ViewOrderForDryerPlan
    {
        public int Required { get; set; }        
        public string MasterCode { get; set; }
        public double TotalNoOfSheets { get; set; }
        public double BalanceQtyForDryerPlan { get; set; }

    }
}
