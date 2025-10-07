using System;

namespace ERP.Domain.Entities
{
    public class ViewOngoingPacking
    {
        public string BuyerName { get; set; }
        public int ScanQuantity { get; set; }
        public DateTime DispatchStartDate { get; set; }
        public string DispatchNo { get; set; }

    }
}
