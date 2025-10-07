using System;

namespace ERP.Domain.Entities
{
    public partial class ViewRMConsumptionList
    {
        public long RMConsumptionId { get; set; }
        public long RItemID { get; set; }
        public long CategoryID { get; set; }
        public double Consumption { get; set; }
        public string CategoryName { get; set; }
        public string SubCategoryName { get; set; }
        public string Code { get; set; }
        public double AverageConsumption { get; set; }
        public string USName { get; set; }
       
    }
}
