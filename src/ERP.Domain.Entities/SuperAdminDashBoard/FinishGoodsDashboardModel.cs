using System;

namespace ERP.Domain.Entities
{
    public class FinishGoodsDashboardModel
    {
        public int TotalNoOfArticle { get; set; }
        public double TotalStockValue { get; set; }
        public double TotalStock { get; set; }
        public int AgeingStockCount { get; set; } // Products not dispatched in last 180 days
    }
}
