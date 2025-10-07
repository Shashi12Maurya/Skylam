using System;

namespace ERP.Domain.Entities
{
    public partial class BuyerApprovalDetails
    {
        public long BuyerApprovalId { get; set; } 
        public long BuyerId { get; set; } 
        public int IsApproved { get; set; } 
        public int ApprovedBy { get; set; } 
        public DateTime ApprovedDate { get; set; }
    }
}
