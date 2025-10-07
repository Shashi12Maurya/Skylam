namespace ERP.Domain.Entities
{
    public partial class InvoiceForPackingDetails
    {
        public long InvoiceForPackingId { get; set; }
        public long InvoiceId { get; set; }
        public long PackingId { get; set; }

        public virtual InvoiceMaster InvoiceMaster { get; set; }
    }
}
