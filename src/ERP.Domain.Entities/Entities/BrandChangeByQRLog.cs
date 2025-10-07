using System;

namespace ERP.Domain.Entities
{
    public partial class BrandChangeByQRLog
    {
        public long BrandChangeQRLogId { get; set; }
        public int OldBrandId { get; set; }
        public int NewBrandId { get; set; }
        public string QRCode { get; set; }
        public DateTime EntryDateTime { get; set; }
        public int UserId { get; set; }
    }
}
