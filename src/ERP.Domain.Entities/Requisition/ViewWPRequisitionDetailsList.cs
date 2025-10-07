using System;

namespace ERP.Domain.Entities
{
    public class ViewWPRequisitionDetailsList
    {
        public long WPRequisitionMasterId { get; set; }
        public string WPRequisitionNo { get; set; }
        public DateTime WPRequisitionDate { get; set; }
        public int SNo { get; set; }
        public int SerialNo { get; set; }
        public long WPRequisitionChildId { get; set; }
        public double RequisitionQty { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public DateTime PlanDate { get; set; }
        public DateTime DiliveryDatePlan { get; set; }
        public string Address { get; set; }
        public string USName { get; set; }
        public string BuyerCode { get; set; }
        public string BuyerName { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string PlanNo { get; set; }
        public string Title { get; set; }

        public string UserName { get; set; }
        public string CName { get; set; }
        public int CancelStatus { get; set; }

    }
}
