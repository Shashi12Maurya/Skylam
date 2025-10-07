namespace ERP.Domain.Entities
{
    public partial class ViewSaleReportArticleWise
    {
        public long DispatchMasterId { get; set; }
        public long BuyerId { get; set; }
        public int Quantity { get; set; }
        public long FitemId { get; set; }
        public string Code { get; set; }
        public string BuyerName { get; set; }
        public long MasterBelongTo { get; set; }
        public long BelongTo { get; set; }
        public string ItemCode { get; set; }
        public int MonthId { get; set; }
        public int Year { get; set; }
        public string Monthname { get; set; }
    }
}
