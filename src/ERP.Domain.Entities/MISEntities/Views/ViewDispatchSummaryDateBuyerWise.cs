using System;

namespace ERP.Domain.Entities
{

    public partial class ViewDispatchSummaryDateBuyerWise
    {
        public long BuyerId { get; set; }
        public string BuyerCode { get; set; }
        public string BuyerName { get; set; }
        public DateTime DispatchCompleteDate { get; set; }
        public int Quantity { get; set; }
        public string ProductCategoryName { get; set; }
        public int Folders { get; set; }
    }
}
