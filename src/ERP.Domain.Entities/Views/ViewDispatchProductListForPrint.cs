using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDispatchProductListForPrint
    {
        public long DispatchMasterId { get; set; }
        public long BuyerId { get; set; }
        public string OrderNo { get; set; }
        public string DispatchNo { get; set; }
        public long DispatchSNo { get; set; }
        public DateTime DispatchDate { get; set; }
        public string VehicleNo { get; set; }
        public string Driver { get; set; }
        public string ContactNo { get; set; }
        public int TotalQty { get; set; }
        public int DispatchCompleteStatus { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
        public int Quantity { get; set; }
        public long FitemId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string BuyerName { get; set; }
        //public string BuyerCode { get; set; }
        public string PremiumType { get; set; }
        public string BuyerAddress { get; set; }
        public string BuyerPhoneNo { get; set; }
        public string BuyerMobileNo { get; set; }
        public string BuyerEmail { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string AddressOffice { get; set; }
        public string AddressWork { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string GSTN { get; set; }
        public string GradeCode { get; set; }
        public string Finish { get; set; }
        public int FinishId { get; set; }
        public string MFName { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public long MasterBelongTo { get; set; }
        public long BelongTo { get; set; }
        public string ProductCategoryName { get; set; }
        public string ProductSubCategoryName { get; set; }
        public string Texture { get; set; }
        public int ProductStatusId { get; set; }
        public int ThicknessId { get; set; }
        public string ProductStatusName { get; set; }
        public string THName { get; set; }
        public string ItemCode { get; set; }
        public string MasterFinish { get; set; }
        public int ThicknessDisplayLevel { get; set; }
        public int FinishDisplayLevel { get; set; }
        public string ShortCode { get; set; }
        public long NumericItemCode { get; set; }
        public int MonthId { get; set; }
        public int Year { get; set; }
        public string Monthname { get; set; }
    }
}