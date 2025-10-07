namespace ERP.Domain.Entities
{
    public class SaleOrderDashboardModel
    {
        // Order counts
        public int NoOfOrder_YearToDate { get; set; }
        public int NoOfOrder_PreviousMonth { get; set; }
        public int NoOfOrder_ThisMonth { get; set; }
        public int NoOfOrder_Today { get; set; }
        public int NoOfOrder_Yesterday { get; set; }

        // Qty totals (int)
        public int NoOfQty_YearToDate { get; set; }
        public int NoOfQty_PreviousMonth { get; set; }
        public int NoOfQty_ThisMonth { get; set; }
        public int NoOfQty_Today { get; set; }
        public int NoOfQty_Yesterday { get; set; }

        // Amount totals in Crores (float)
        public double TotalAmount_YearToDate_Cr { get; set; }
        public double TotalAmount_PreviousMonth_Cr { get; set; }
        public double TotalAmount_ThisMonth_Cr { get; set; }
        public double TotalAmount_Today_Cr { get; set; }
        public double TotalAmount_Yesterday_Cr { get; set; }
    }
}
