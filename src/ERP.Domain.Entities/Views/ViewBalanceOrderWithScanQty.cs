using System;

namespace ERP.Domain.Entities
{
    public partial class ViewBalanceOrderWithScanQty
    {
        public long OrderMasterID { get; set; }
        public string OrderNo { get; set; }
        public string BuyerName { get; set; }
        public long OrderChildID { get; set; }
        public long FitemId { get; set; }
        public int OrderQty { get; set; }
        public long DispatchMasterId { get; set; }
        public string DispatchNo { get; set; }
        public int ScanQty { get; set; }
        public int DispatchCompleteStatus { get; set; }
        public string GradeCode { get; set; }
        public string Code { get; set; }
        public int ThicknessId { get; set; }
        public int FinishId { get; set; }
        public string MFName { get; set; }
        public string THName { get; set; }
        public string MasterFinish { get; set; }
        public long BuyerId { get; set; }
        public int IsApproved { get; set; }
        public string MasterCode { get; set; }
        public DateTime OrderDate { get; set; }
        public long ProductSubCategoryId { get; set; }
        public int DispatchWithQR { get; set; }
        public long CurrentStock { get; set; }
        public string ProductSubCategoryName { get; set; }
        public long OrderSheetCloseId { get; set; }
        public DateTime CloseDate { get; set; }
        public string CloseRemark { get; set; }
        public int CancelStatus { get; set; }
    }
}
