namespace ERP.Domain.Entities
{
    public partial class Tally_ViewInvoiceChild
	{
        public long DomesticInvoiceChildID { get; set; }
        public long DomesticInvoiceID { get; set; }
        public int SNo { get; set; }
        public long FitemId { get; set; }
        //public string PartyCode { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int ProductSizeId { get; set; }
        public string ProductSize { get; set; }
        public string Color { get; set; }
        public double Amount { get; set; }
        public int Qty { get; set; }
        public double Rate { get; set; }
        public string Unit { get; set; }
        public int HSNId { get; set; }
        public string HSNCode { get; set; }
        public int TaxId { get; set; }
        public string Tax { get; set; }
        public double IGSTPer { get; set; }
        public double IGSTAmt { get; set; }
        public double CGSTPer { get; set; }
        public double CGSTAmt { get; set; }
        public double SGSTPer { get; set; }
        public double SGSTAmt { get; set; }
        public double TaxPer { get; set; }
        public double AmtAfterTax { get; set; }
        public string OrderNo { get; set; }

        public double ActualRate { get; set; }
        public double LineDiscountPer { set; get; }
        public double LineDiscountAmount { set; get; }
        public double FinalRate { set; get; }
        public string ProductSubCategoryName { set; get; }


    }
}
