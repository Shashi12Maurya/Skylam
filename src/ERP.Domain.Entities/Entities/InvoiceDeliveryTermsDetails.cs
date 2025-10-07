using System;

namespace ERP.Domain.Entities
{
    public partial class InvoiceDeliveryTermsDetails
    {
        public long InvoiceDeliveryTermsId { get; set; }
        public string InvoiceDeliveryTermsName { get; set; }
        public string InvoiceDeliveryTermsDesc { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
    }
}
