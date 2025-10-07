using System;

namespace ERP.Domain.Entities
{
    public partial class DelLog_SaleOrderMaster
    {
        public long SaleOrderLogId { get; set; }
        public long OrderMasterID { get; set; }
        public long BuyerId { get; set; }
        public int TotalQty { get; set; }
        public int UserID { get; set; }
        public DateTime SaleOrderDeleteDateTime { get; set; }

    }
}
