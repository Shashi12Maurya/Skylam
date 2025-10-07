namespace ERP.Domain.Entities
{
    public partial class INV_DispatchInvoice
    {
        public long DispatchInvoiceID { get; set; }

        public long DomesticInvoiceID { get; set; }
        public long DispatchMasterID { get; set; }
        public virtual INV_DomesticInvoiceMaster INV_DomesticInvoiceMaster { get; set; }
    }
}
