using System;

namespace ERP.Domain.Entities
{
    public class RMStockConsumptionSummary
    {
        public long RItem_Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Full_Name { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string SubCategoryName { get; set; } = string.Empty;
        public double TotalConsumptionInLastXDays { get; set; }
        public double AvgDailyConsumption { get; set; }
        public double TotalCurrentStock { get; set; }
        public double DaysOfStockAvailable { get; set; }  // nullable if no consumption
        public double ShortageQty { get; set; }
        public int LeadTimeDays { get; set; }
        public int BufferDays { get; set; }
        public double BufferStock { get; set; }
    }
}
