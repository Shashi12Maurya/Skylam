namespace ERP.Domain.Entities
{
    public partial class IssueRMForSampleChild
    {
        public long IssueRMSampleChildId { get; set; }
        public long IssueRMSampleMasterId { get; set; }
        public long RitemID { get; set; }
        public long RackID { get; set; }
        public long SupplierID { get; set; }
        public string LotNo { get; set; }
        public double IssueQty { get; set; }
        public double IssueRate { get; set; }
        public double Amount { get; set; }
        public string Remark { get; set; }
        public int SNo { get; set; }
        public virtual IssueRMForSampleMaster IssueRMForSampleMaster { get; set; }
    }
}
