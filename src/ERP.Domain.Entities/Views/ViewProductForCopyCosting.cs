namespace ERP.Domain.Entities
{
    public partial class ViewProductForCopyCosting
    {
        public long FitemId { get; set; }
        public long ProductMultipleSizeId { get; set; }
        public string CodeWithSize { get; set; }
        public long BelongTo { get; set; }
    }
}
