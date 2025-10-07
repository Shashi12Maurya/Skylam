using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class DispatchMaster
    {
        public long DispatchMasterId { get; set; }
        public long BuyerId { get; set; }
        public string OrderNo { get; set; }
        public string DispatchNo { get; set; }
        public long DispatchSNo { get; set; }
        public DateTime DispatchDate { get; set; }
        public string VehicleNo { get; set; }
        public string Driver { get; set; }
        public string ContactNo { get; set; }
        public int TotalQty { get; set; }
        public int DispatchCompleteStatus { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
        public DateTime DispatchCompleteDate { get; set; }
        //public string OrderIds { get; set; }
        public long OrderId { get; set; }
        public virtual ICollection<DispatchChild> DispatchChild { get; set; }
    }
}
