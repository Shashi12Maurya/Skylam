using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class RMConsumptionDetail
    {
        public string RMCode { get; set; }
        public string RMName { get; set; }
        public string UnitName { get; set; }
        public double TotalConsumption { get; set; }
        public int RMConsumeDays { get; set; }
        public double AvgConsumption { get; set; }
        public int MinRequirementDays { get; set; }
        public double MinRequirement { get; set; }
        public int MaxRequirementDays { get; set; }
        public double MaxRequirement { get; set; }
        public double CurrentStock { get; set; }
        public long CategoryID { get; set; }
        public string CategoryName { get; set; }
        public long SubCategoryID { get; set; }
        public string SubCategoryName { get; set; }
    }
}
