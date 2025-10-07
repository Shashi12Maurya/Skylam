using System;

namespace ERP.Domain.Entities
{
    public partial class SaleOrderCancelLog
    {
        public long OrderCancelLogId { get; set; }
        public long OrderId { get; set; }
        public int CancelBy { get; set; }
        public DateTime CancelDate { get; set; }
    }
}
