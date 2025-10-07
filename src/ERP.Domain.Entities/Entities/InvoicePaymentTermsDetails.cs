using System;

namespace ERP.Domain.Entities
{
    public partial class InvoicePaymentTermsDetails
    {
        public long InvoicePaymentTermsId { get; set; }
        public string InvoicePaymentTermsName { get; set; }
        public string InvoicePaymentTermsDesc { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
    }
}
