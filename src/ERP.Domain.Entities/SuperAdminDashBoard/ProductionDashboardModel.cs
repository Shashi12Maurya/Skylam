using System;

namespace ERP.Domain.Entities
{
    public class ProductionDashboardModel
    {
        public int NoOfQty_YearToDate { get; set; }
        public int NoOfQty_ThisMonth { get; set; }
        public int NoOfQty_Today { get; set; }
        public int NoOfQty_Yesterday { get; set; }
    }
}
