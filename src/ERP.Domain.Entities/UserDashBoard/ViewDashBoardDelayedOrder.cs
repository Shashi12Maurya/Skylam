using System;

namespace ERP.Domain.Entities
{
    public class ViewDashBoardDelayedOrder
    {
        public long OrderMasterId { get; set; }
        public string OrderNo { get; set; }
        public DateTime MyDeliveryDate { get; set; }
        public int DelayDays { get; set; }
        public string DeliveryDate { get; set; }
    }
}
