namespace ERP.Domain.Entities
{
    public partial class ViewIssueRMForSampleMaster
    {
        public long IssueRMSampleMasterId { get; set; }
        public long FitemId { get; set; }
        public string ProductCode { get; set; }
        public string IssueRMSampleNo { get; set; }
        public string Code { get; set; }
        public string IssueRMSampleTo { get; set; }
        public System.DateTime IssueRMSampleDate { get; set; }
        public string SessionYear { get; set; }
        public long IssueRMSampleChildId { get; set; }
        public long RitemID { get; set; }
        public long SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string USName { get; set; }
        public long RackId { get; set; }
        public string RackNo { get; set; }
        public string LotNo { get; set; }
        public double IssueQty { get; set; }
        public double IssueRate { get; set; }
        public double Amount { get; set; }
        public string Remark { get; set; }

        public string CompanyName { get; set; }
        public string AddressWork { get; set; }
        public string Phone { get; set; }
        public string GSTN { get; set; }
        public int SNo { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public int ReturnQty { get; set; }

        public long BranchId { get; set; }
        public string BranchCode { get; set; }

    }
}
