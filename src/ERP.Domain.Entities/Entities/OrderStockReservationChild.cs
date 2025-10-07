using System;

namespace ERP.Domain.Entities
{
    public partial class OrderStockReservationChild
    {
        public long ReservationChildId { get; set; }
        public long ProductId { get; set; }
        public long BrandId { get; set; }
        public string GradeCode { get; set; }
        public int OrderQuantity { get; set; }
        public int ReserveQuantity { get; set; }
        public int Balance { get; set; }
        public long ReservationMasterId { get; set; }
        public virtual OrderStockReservationMaster OrderStockReservationMaster { get; set; }
    }
}
