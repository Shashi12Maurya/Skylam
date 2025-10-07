using System;

namespace ERP.Domain.Entities
{
    public class BelowAvgDispatchReportModel
    {
        public long FitemId { get; set; }
        public string Code { get; set; }
        public string GradeCode { get; set; }
        public string ProductCategoryName { get; set; }
        public string ProductSubCategoryName { get; set; }
        public long CurrentStock { get; set; }
        public int TotalDispatchInLastDays { get; set; }
        public double MinRequiredStockForThreshold { get; set; }
        public double AvgDailyDispatch { get; set; }
        public double DaysOfStockAvailable { get; set; }
        public double ShortageQty { get; set; }
    }
}
