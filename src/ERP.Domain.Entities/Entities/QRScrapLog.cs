using System;

namespace ERP.Domain.Entities
{
    public partial class QRScrapLog
    {
        public long QRScrapLogId { get; set; }
        public long ProductId { get; set; }
        public string QRCode { get; set; }
        public DateTime QRScrapDateTime { get; set; }
        public int UserId { get; set; }
    }
}
