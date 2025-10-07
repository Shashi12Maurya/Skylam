using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductionPlanDetails
    {
        public long ProductionPlanChildId { get; set; }
        public long ProductionPlanId { get; set; }       
        public long DayLiteId { get; set; }              
        public long ProductId { get; set; }        
        public int ThicknessId { get; set; }        
        public int PlanQty { get; set; }             
        public long OrderId { get; set; }             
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
        public int DayLite { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string MasterFinish { get; set; }
        public string THName { get; set; }
        public string OrderNo { get; set; }
        public string PressName { get; set; }
        public string ProductionSideName { get; set; }
        public string PlanByName { get; set; }
        public long SNo { get; set; }
        public string CompanyName { get; set; }
        public string AddressWork { get; set; }
        public string Phone { get; set; }
        public string GSTN { get; set; }
        public string MasterCode { get; set; }
        public string FinishName { get; set; }
        public string Size { get; set; }
        public string ShortName { get; set; }
        public long  NumericItemCode { get; set; }
        public long ShiftId { get; set; }
        public string ShiftName { get; set; }
        //public string DoneByName { get; set; }
        public int PlannedQty { get; set; }
        public int NoOfPlate { get; set; }
        public int TissueOrBarrierId { get; set; }
        public int RangeId { get; set; }
        public int RCId { get; set; }
        //public long ErrorCodeId { get; set; }
        public string TissueOrBarrierName { get; set; }
        public string RangeName { get; set; }
        public string RCName { get; set; }
        //public string ErrorCode { get; set; }
        //public long ProductionQCId { get; set; }
        //public int BGradeQty { get; set; }
       // public int DoneById { get; set; }
        public int RunningDayLiteId { get; set; }
        public string MasterFinishName { get; set; }
        public long MasterFinishId { get; set; }
        public int FinishId { get; set; }
        public int TotalPlanQty { get; set; }
        public int ApprovedBy { get; set; }
        public int ApproveStatus { get; set; }
        public DateTime ApproveDate { get; set; }
        public string ApprovedByName { get; set; }
        public string BatchNo { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public string BuyerName { get; set; }
        public long BuyerId { get; set; }
        public string BuyerCode { get; set; }
    }
}
