using System;

namespace ERP.Domain.Entities
{
    public class ViewRequisitionMasterList
    {
        public long PlanId { get; set; }
        public string BuyerCode { get; set; }
        public string BuyerName { get; set; }
        public long BranchId { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string PlanNo { get; set; }
        public long WPRequisitionMasterId { get; set; }
        public string WPRequisitionNo { get; set; }
        public DateTime WPRequisitionDate { get; set; }
        public string UserName { get; set; }
        public DateTime PlanDate { get; set; }
        public DateTime DiliveryDatePlan { get; set; }
        public int CancelStatus { get; set; }

    }
}
