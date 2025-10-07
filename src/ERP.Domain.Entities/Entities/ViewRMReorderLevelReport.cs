using System;

namespace ERP.Domain.Entities
{
    public partial class ViewRMReorderLevelReport
    {
        public long RMConsumptionId { get; set; }
        public long RItemID { get; set; }
        public long CategoryID { get; set; }
        public double Consumption { get; set; }
        public string CategoryName { get; set; }
        public string SubCategoryName { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public double TotalCurrentStock { get; set; }
        public double AverageConsumption { get; set; }
        public double Shortage { get; set; }
        public string USName { get; set; }
       
    }
}
