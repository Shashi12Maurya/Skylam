using System;

namespace ERP.Domain.Entities
{
    public partial class ViewBalanceOrderForProduction
    {
        public long OrderMasterID { get; set; }
        public string OrderNo { get; set; }
        public long OrderChildID { get; set; }
        public long FitemId { get; set; }
        public int OrderQty { get; set; }

        //public int DispatchCompleteStatus { get; set; }
        public string Code { get; set; }
        public int ThicknessId { get; set; }
        public int FinishId { get; set; }
        public string MFName { get; set; }
        public string THName { get; set; }
        public string MasterFinish { get; set; }
        public int PlannedQty { get; set; }
        public long MasterFinishId { get; set; }
        public string MasterFinishName { get; set; }
        public long BuyerId { get; set; }
        public string BuyerName { get; set; }
        public string BuyerCode { get; set; }
        public string GradeCode { get; set; }
        public int ScanQty { get; set; }
        public int BalanceToPlan { get; set; }
        public int Planned { get; set; }
        public long OrderSheetCloseId { get; set; }
        public int ToBePlanQty { get; set; }
        public int CancelStatus { get; set; }
        public string ItemCode { get; set; }
        public DateTime OrderDate { get; set; }
    }
}
