using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Invoice.Models
{
    public partial class InvoiceChildModel
    {
        //invoiceChild
        public long InvoiceChildID { get; set; }
        public long InvoiceID { get; set; }
        public long FitemID { get; set; }
        public int Qty { get; set; }
        public double Price { get; set; }
        public double Amount { get; set; }
        public int SNo { get; set; }

        public string Pricestr { get; set; }            //hide for a purpose

        //product
        public string Code { get; set; }
        public string ItemCode { get; set; }
        public string Name { get; set; }
        public string PartyCode { get; set; }
        public string Description { get; set; }
        public string GradeCode { get; set; }

        //packing child
        public long PackingChildID { get; set; }
        public long PackingID { get; set; }
        public int PackingQty { get; set; }

        public string QtyUnit { get; set; }
        public string Unit { get; set; }
        [Display(Name = "Carton No")]
        public int CartonNo { get; set; }

        //color
        public string CLName { get; set; }

        public int ProductSizeId { get; set; }
        public string ProductSizeName { get; set; }

        public double ItemWeight { get; set; }
        public double TotalItemWeight { get; set; }

        public double Rate { get; set; }
        public double AmountWithOutTax { get; set; }
        public double Tax { get; set; }
        public double AmountWithTax { get; set; }
        public string PackingNo { get; set; }
        public string OrderNo { get; set; }
        public int TaxId { get; set; }
        public double TaxPer { get; set; }
        public string HSNCode { get; set; }
        public int HSNId { get; set; }
        [Display(Name = "Total IGST")]
        public double TotalIGST { get; set; }
        [Display(Name = "Total CGST")]
        public double TotalCGST { get; set; }
        [Display(Name = "Total SGST")]
        public double TotalSGST { get; set; }

        [Display(Name = "IGST %")]
        public double IGSTPer { get; set; }
        [Display(Name = "IGST")]
        public double IGSTAmt { get; set; }

        [Display(Name = "CGST %")]
        public double CGSTPer { get; set; }
        [Display(Name = "CGST")]
        public double CGSTAmt { get; set; }

        [Display(Name = "SGST %")]
        public double SGSTPer { get; set; }
        [Display(Name = "SGST")]
        public double SGSTAmt { get; set; }

        [Display(Name = "After Tax")]
        public double AmtAfterTax { get; set; }
        [Display(Name = "Total Amount After Tax")]
        public double TotalAmtAfterTax { get; set; }
        public string TaxName { get; set; }
        public long OrderMasterId { get; set; }
        public double ActualRate { get; set; }
        public double LineDiscountPer { set; get; }
        public double LineDiscountAmount { set; get; }
        public double FinalRate { set; get; }
    }
}
