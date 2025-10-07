namespace ERP.Domain.Entities
{
    public partial class ViewSampleRMForMaterialAnalysis
    {
        public long FitemId { get; set; }
        public string ProductCode { get; set; }
        public string Code { get; set; }
        public long RitemID { get; set; }
        public string USName { get; set; }
        public int SizeId { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public int ReturnQty { get; set; }
        public double IssueQty { get; set; }

    }
}
