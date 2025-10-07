namespace ERP.Domain.Entities
{
    public partial class ViewPackingForDomesticInvoice
    {
        //packingchild

        public long PackingId { get; set; }
        public long PackingChildID { get; set; }
        public long DomesticInvoiceId { get; set; }
        public int CartonNo { get; set; }
        public int PackingQty { get; set; }
        public string Code { get; set; }
        public string Unit { get; set; }
        public string PartyCode { get; set; }
        public string Description { get; set; }

        //saleorderchild
        public long FitemId { get; set; }
        public double Price { get; set; }

        //saleordermaster

        //carton

        //color
        public string CLName { get; set; }

        public string ProductSizeName { get; set; }
        public string PackingNo { get; set; }

    }
}
