using System;

namespace ERP.Domain.Entities
{
    public partial class BuyerIfOtherThenConsigneeDetails
    {
        public long BuyerIfOtherThenConsigneeId { get; set; }
        public string BuyerIfOtherThenConsigneeName { get; set; }
        public string BuyerIfOtherThenConsigneeAddress { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
    }
}
