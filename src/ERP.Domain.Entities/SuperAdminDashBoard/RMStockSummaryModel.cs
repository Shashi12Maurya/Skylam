using System;

namespace ERP.Domain.Entities
{
    public class RMStockSummaryModel
    {
        public double TotalAmountInCr { get; set; }
        public int NoOfRM { get; set; }
        public double POPipeLineQty { get; set; }
        public int NoOfRMBelowMinLevel { get; set; }
    }
}
