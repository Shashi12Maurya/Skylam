using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductionPlanMaster
    {
        public long ProductionPlanId { get; set; }
        public long PressId { get; set; }
        public int ProductionSideId { get; set; }
        public long LoadNo { get; set; }
        public string Remarks { get; set; }
        public DateTime PlanDate { get; set; }
        public long PRDId { get; set; }
        public int PlanBy { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public int TotalPlanQty { get; set; }
        public string PressName { get; set; }
        public string ProductionSideName { get; set; }
        public string PlanByName { get; set; }
        public long ShiftId { get; set; }
        public string ShiftName { get; set; }
        public int ApprovedBy { get; set; }
        public int ApproveStatus { get; set; }
        public DateTime ApproveDate { get; set; }
        public string ApprovedByName { get; set; }
        public string BatchNo { get; set; }
        public int QCScannedVerifiedQty { get; set; }
        public int BalanceToQCScanVerified { get; set; }
        public int MoveToNextDay { get; set; }
    }
}
