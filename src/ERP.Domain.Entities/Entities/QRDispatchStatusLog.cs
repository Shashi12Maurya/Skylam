using System;

namespace ERP.Domain.Entities
{
    public partial class QRDispatchStatusLog
    {
        public long QRDispatchStatusLogId { get; set; }
        public string SourceFrom { get; set; }
        public string QRCode { get; set; }
        public int OldQRDispatchStatus { get; set; }
        public int NewQRDispatchStatus { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDateTime { get; set; }
    }
}
