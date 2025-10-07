using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDispatchForReturnSheets
    {
        public long DispatchMasterId { get; set; }
        public long BuyerId { get; set; }
        public string QRCode { get; set; }
        public string BuyerName { get; set; }
        public int DispatchCompleteStatus { get; set; }

    }
}
