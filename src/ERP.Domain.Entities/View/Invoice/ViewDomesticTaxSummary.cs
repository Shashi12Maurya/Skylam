using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDomesticTaxSummary
    {
        public long DomesticInvoiceID { get; set; }
        public double TaxableValue { get; set; }
        public string HSNCode { get; set; }
        public string Tax { get; set; }
        public double TaxPer { get; set; }
        public double TaxAmount { get; set; }
        public DateTime ApprovedDate { get; set; }
        public int ApprovedBy { get; set; }
        public int IsApproved { get; set; }
        public long DomesticInvoiceApprovalId { get; set; }
        public string DomesticApprovedBy { get; set; }

    }
}
