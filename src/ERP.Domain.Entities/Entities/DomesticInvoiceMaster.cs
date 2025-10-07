using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class DomesticInvoiceMaster
    {
        public long DomesticInvoiceID { get; set; }
        public long DomesticInvoiceSNo { get; set; }
        public string DomesticInvoiceNo { get; set; }
        public DateTime DomesticInvoiceDate { get; set; }
        public long BuyerID { get; set; }
        public string BuyerAddress { get; set; }
        public long BranchId { get; set; }
        public int CID { get; set; }
        public string CSName { get; set; }
        public string MultiPackingNo { get; set; }
        public string BuyerOrderno { get; set; }
        public string PackingMarks { get; set; }
        public string ShippingMarks { get; set; }
        public string CartonsDimension { get; set; }
        public int TotalCarton { get; set; }
        public double GrossWeight { get; set; }
        public double NetWeight { get; set; }
        public double TotalVol5 { get; set; }
        public double TotalVol6 { get; set; }
        public double TotalIGST { get; set; }
        public double TotalCGST { get; set; }
        public double TotalSGST { get; set; }
        public string AmtWords { get; set; }
        public int TotalQty { get; set; }
        public double TotalAmount { get; set; }
        public double TotalTaxAmount { get; set; }
        public double TotalAmountAfterTax { get; set; }
        public double Freight { get; set; }
        public double SH { get; set; }
        public double Other { get; set; }
        public double RoundOff { get; set; }
        public double NetAmount { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public double LessDiscount { get; set; }
        public double AdvanceAmount { get; set; }
        public string Reference { get; set; }
        public virtual ICollection<DomesticInvoiceChild> DomesticInvoiceChild { get; set; }

        public virtual ICollection<DomesticInvoiceForPackingDetails> DomesticInvoiceForPackingDetails { get; set; }
    }
}
