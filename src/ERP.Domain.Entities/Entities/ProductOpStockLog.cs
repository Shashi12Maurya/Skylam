using System;

namespace ERP.Domain.Entities
{
    public partial class ProductOpStockLog
    {
        public long ProductOpStockLogId { get; set; }
        public string BatchNo { get; set; }
        public long ProductId { get; set; }
        public long RackId { get; set; }
        public string GradeCode { get; set; }
        public string QRCode { get; set; }
        public string DeleteType { get; set; }
        public DateTime QRCodeDeleteDateTime { get; set; }
        public int UserId { get; set; }
        public string ReasonForDelete { get; set; }
    }
}
