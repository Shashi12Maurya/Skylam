using System;

namespace ERP.Domain.Entities
{
    public partial class ViewMISDispatchList
    {
        public long DispatchMasterId { get; set; }
        public long BuyerId { get; set; }
        public string DispatchNo { get; set; }
        public string VehicleNo { get; set; }
        public string Driver { get; set; }
        public string ContactNo { get; set; }
        public int DispatchCompleteStatus { get; set; }
        public string BuyerName { get; set; }
        public string BuyerCode { get; set; }
        public DateTime DispatchCompleteDate { get; set; }
        public int TotalQty { get; set; }

    }
}
