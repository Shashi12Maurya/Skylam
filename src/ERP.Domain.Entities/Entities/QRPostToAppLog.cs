using System;

namespace ERP.Domain.Entities
{
    public partial class QRPostToAppLog
    {
        public long QRPostToAppLogId { get; set; }
        public string ERPRefID { get; set; }
        public DateTime EntryDate { get; set; }
        public int UserId { get; set; }
        public string ResponseOfAPI { get; set; }

    }
}
