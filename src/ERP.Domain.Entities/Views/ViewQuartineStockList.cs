using System;

namespace ERP.Domain.Entities
{
    public partial class ViewQuartineStockList
    {
        public long FitemId { get; set; }
        public string Code { get; set; }
        public int Quantity { get; set; }
        public string MasterCode { get; set; }
        //public long ProductionPlanId { get; set; }
        //public long PressId { get; set; }
        //public long LoadNo { get; set; }
        //public DateTime PlanDate { get; set; }
        //public string PressName { get; set; }
        //public int TotalPlanQty { get; set; }

        //public int QCScannedVerifiedQty { get; set; }
        //public int BalanceToQCScanVerified { get; set; }
    }
}
