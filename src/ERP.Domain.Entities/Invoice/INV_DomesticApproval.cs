using System;

namespace ERP.Domain.Entities
{
    public partial class INV_DomesticApproval
    {
        public long DomesticInvoiceApprovalId { get; set; } 
        public long DomesticInvoiceID { get; set; } 
        public int IsApproved { get; set; } 
        public int ApprovedBy { get; set; } 
        public DateTime ApprovedDate { get; set; }
    }
}
