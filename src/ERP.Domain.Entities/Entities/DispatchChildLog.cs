using System;

namespace ERP.Domain.Entities
{
    public partial class DispatchChildLog
    {
        public long DispatchChildLogId { get; set; }
        public long ProductId { get; set; }
        public string QRCode { get; set; }
        public string ReasonForDelete { get; set; }
        public DateTime QRCodeDeleteDateTime { get; set; }
        public int UserId { get; set; }
    }
}
