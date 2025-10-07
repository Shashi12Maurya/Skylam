using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class POPDispatchMaster
    {
        public long POPDispatchMasterId { get; set; }
        public long BuyerId { get; set; }
        public string POPDispatchNo { get; set; }
        public long POPDispatchSNo { get; set; }
        public DateTime POPDispatchDate { get; set; }
        public string VehicleNo { get; set; }
        public string Driver { get; set; }
        public string ContactNo { get; set; }
        public int TotalQty { get; set; }
        public int POPDispatchCompleteStatus { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
        public DateTime POPDispatchCompleteDate { get; set; }
        public virtual ICollection<POPDispatchChild> POPDispatchChild { get; set; }

    }
}
