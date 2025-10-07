using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class OrderStockReservationMaster
    {
        public long ReservationMasterId { get; set; }
        public long BuyerId { get; set; }
        public long OrderId { get; set; }
        public DateTime OrderStockReservationDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
        public virtual ICollection<OrderStockReservationChild> OrderStockReservationChild { get; set; }
    }
}
