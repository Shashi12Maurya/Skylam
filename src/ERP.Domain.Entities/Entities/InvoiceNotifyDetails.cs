using System;

namespace ERP.Domain.Entities
{
    public partial class InvoiceNotifyDetails
    {
        public long InvoiceNotifyId { get; set; }
        public string InvoiceNotifyName { get; set; }
        public string InvoiceNotifyAddress { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
    }
}
