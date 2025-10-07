using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class TblRMConsumption
    {
        
        public long RMConsumptionId { get; set; }
        public long RItemID { get; set; }
        public double Consumption { get; set; }
        public DateTime? EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int? UserId { get; set; }
    }
}
