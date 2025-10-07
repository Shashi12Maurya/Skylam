using System;

namespace ERP.Domain.Entities
{
    public partial class SaleOrderChild
    {
        public long OrderChildID { get; set; }
        public long OrderMasterID { get; set; }
        public long FitemId { get; set; }
        public int Qty { get; set; }
        public int Size { get; set; }
        public double Price { get; set; }
        public double Amount { get; set; }
        public string OrderChildRemark { get; set; }
        public DateTime ChildDeliveryDate { get; set; }
        public int TransportId { get; set; }
        public int SNo { get; set; }
        public DateTime ChildMyDeliveryDate { get; set; }
        public virtual SaleOrderMaster SaleOrderMaster { get; set; }
        public int TaxId { get; set; }
        public double IGSTPer { get; set; }
        public double IGSTAmt { get; set; }
        public double CGSTPer { get; set; }
        public double CGSTAmt { get; set; }
        public double SGSTPer { get; set; }
        public double SGSTAmt { get; set; }
        public double AmtAfterTax { get; set; }
        public double DiscountPerSheet { get; set; }
        public string GradeCode { get; set; }
        public string TaxExcludedOrIncluded { get; set; }
    }
}
