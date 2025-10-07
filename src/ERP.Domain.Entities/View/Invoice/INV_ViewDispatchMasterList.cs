using System;

namespace ERP.Domain.Entities
{
    public partial class INV_ViewDispatchMasterList
    {
        public long DispatchMasterId { get; set; }
        public long BuyerId { get; set; }

        public string DispatchNo { get; set; }
        public long DispatchSNo { get; set; }
        public DateTime DispatchDate { get; set; }
        public string VehicleNo { get; set; }
        public string Driver { get; set; }
        public string ContactNo { get; set; }

        public int DispatchCompleteStatus { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
        public string BuyerName { get; set; }
        public string BuyerCode { get; set; }
        public string ContactPerson { get; set; }
        public string BuyerAddress { get; set; }
        public DateTime DispatchCompleteDate { get; set; }
        public int TotalQty { get; set; }
        public string OrderNo { get; set; }

    }
}
