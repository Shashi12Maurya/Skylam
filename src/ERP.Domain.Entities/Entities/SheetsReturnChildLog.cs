using System;

namespace ERP.Domain.Entities
{
    public partial class DelLog_SheetsReturnChild
    {
        public long ReturnChildLogId { get; set; }
        public long SheetsReturnId { get; set; }
        public long ProductId { get; set; }
        public string QRCode { get; set; }
        public string ReasonForDelete { get; set; }
        public DateTime QRCodeDeleteDateTime { get; set; }
        public int UserId { get; set; }
    }
}
