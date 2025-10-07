namespace ERP.Domain.Entities
{
    public partial class DomesticInvoiceForPackingDetails
    {
        public long InvoiceForPackingId { get; set; }
        public long DomesticInvoiceId { get; set; }
        public long PackingId { get; set; }

        public virtual DomesticInvoiceMaster DomesticInvoiceMaster { get; set; }
    }
}
