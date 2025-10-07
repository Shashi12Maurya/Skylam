namespace ERP.Domain.Entities
{
    public partial class ViewIssueRMForSampleReturn
    {
        public long IssueRMForSampleReturnId { get; set; }
        public long FitemId { get; set; }
        public string ProductCode { get; set; }
        public string Code { get; set; }
        public System.DateTime ReturnDate { get; set; }
        public long RitemID { get; set; }
        public long SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string Unit { get; set; }
        public long RackId { get; set; }
        public string RackNo { get; set; }
        public string LotNo { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public double ReturnQty { get; set; }

    }
}
