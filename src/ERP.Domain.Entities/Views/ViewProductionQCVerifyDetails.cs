using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductionQCVerifyDetails
    {
        public long QCVerifyId { get; set; }
        public long QCId { get; set; }
        public int QCCompleteStatus { get; set; }
        public DateTime QCCompleteDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
        //public long PressId { get; set; }
        public long QCVerifyChildId { get; set; }
        public string GradeCode { get; set; }
        public long ErrorCodeId { get; set; }
        public string QRCode { get; set; }
        public DateTime QCDateTime { get; set; }
        public int QCVerifyBy { get; set; }
        public int Quantity { get; set; }
        public string ErrorCode { get; set; }
        public string UserName { get; set; }
        //public string Presss { get; set; }
        public string LoadId { get; set; }
        public string BatchNo { get; set; }
        public int Delite { get; set; }

        public long ProductId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public DateTime ProductOpStockEntryDate { get; set; }
        public long PRDId { get; set; }
        public int SourceOfQR { get; set; }
        //public long ShiftId { get; set; }
        //public string ShiftName { get; set; }
        //public long LoadNo { get; set; }
        public string Design { get; set; }
        public int ThicknessId { get; set; }
        public int RangeId { get; set; }
        public int FinishId { get; set; }
        public string THName { get; set; }
        public string MFName { get; set; }
        public string Remarks { get; set; }
        public string RangeName { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public int BGradeQty { get; set; }
        public string Description { get; set; }
        public long MasterBelongTo { get; set; }
        public long BelongTo { get; set; }
        public string ProductCategoryName { get; set; }
        public string ProductSubCategoryName { get; set; }
        public string CName { get; set; }
        public string AddressOffice { get; set; }
        public DateTime QCDate { get; set; }
        public int Verify { get; set; }
        public string Presss { get; set; }
    }
}