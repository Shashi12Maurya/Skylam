namespace ERP.Domain.Entities
{
    public partial class InvoiceChild
    {
        public long InvoiceChildID { get; set; }
        public long InvoiceID { get; set; }
        public long FitemID { get; set; }
        public int ProductSizeId { get; set; }
        public int Qty { get; set; }
        public double Price { get; set; }
        public double Amount { get; set; }
        public int SNo { get; set; }
        public double ItemWeight { get; set; }
        public double TotalItemWeight { get; set; }
        public double Rate { get; set; }
        public double AmountWithOutTax { get; set; }
        public double Tax { get; set; }
        public double AmountWithTax { get; set; }

        public virtual InvoiceMaster InvoiceMaster { get; set; }
    }
}
