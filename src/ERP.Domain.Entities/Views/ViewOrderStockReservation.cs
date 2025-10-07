using System;

namespace ERP.Domain.Entities
{
    public partial class ViewOrderStockReservation
    {

        public long ReservationChildId { get; set; } // int
        public long ReservationMasterId { get; set; } // int
        public long ProductId { get; set; } // int
        public long BrandId { get; set; } // bigint to long
        public string GradeCode { get; set; } // nvarchar to string
        public int OrderQuantity { get; set; } // float to double
        public int ReserveQuantity { get; set; } // float to double
        public int Balance { get; set; } // float to double
        public long BuyerId { get; set; } // int
        public long OrderId { get; set; } // int
        public DateTime OrderStockReservationDate { get; set; } // DateTime
        public string Name { get; set; } // nvarchar to string
        public string Code { get; set; } // nvarchar to string
        public string BrandName { get; set; } // nvarchar to string
        public string BuyerName { get; set; } // nvarchar to string
        public string OrderNo { get; set; } // nvarchar to string

    }
}
