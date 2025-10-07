namespace ERP.Domain.Entities
{
    public class ViewWPRequisitionRMDetails
    { 
        public long PlanId { get; set; }
        public string PlanNo { get; set; }

        //Ritem
        public long RitemId { get; set; }
        public string Code { get; set; }
        public string Full_Name { get; set; }
        public string CostUnitSName { get; set; }
        public string Title { get; set; }

        public double RequestedQty { get; set; }
        public double RMStock { get; set; }
        public double WPRequisitionIssueQty { get; set; }
        public double ReserveQty { get; set; }
        public string Address { get; set; }
        public double ScrapUsesQty { get; set; }
        public long BranchId { get; set; }
        public string BranchCode { get; set; }
        public long WPRequisitionChildId { get; set; }
        public long WPRequisitionMasterId { get; set; }
    }
}
