using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class RMMinMaxLevelSearch
    {
        public int RMConsumptionDays { get; set; }
        public int MinDays { get; set; }
        public int MaxDays { get; set; }
        public long? CategoryID { get; set; }
        public long? SubCategoryID { get; set; }
    }
}
