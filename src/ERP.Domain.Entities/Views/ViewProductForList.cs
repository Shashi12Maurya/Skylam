using System;

namespace ERP.Domain.Entities
{
    // ViewProductForList
    public class ViewProductForList
    {
        public long Belongto { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        //public string Unit { get; set; }
        public string CodeAlias { get; set; }
        public string Barcode { get; set; }
        public string ProductSubCategoryName { get; set; }
        public string ProductCategoryName { get; set; }
        public long ProductCategoryID { get; set; }
        public long ProductSubCategoryID { get; set; }
        public long FitemId { get; set; }
        public long MasterBelongTo { get; set; }
        public string BuyerCode { get; set; }
        public long BuyerId { get; set; }
        //public string CLName { get; set; }
        public string ProductSizeName { get; set; }
        public string PartyCode { get; set; }
        public string ProductTypeName { get; set; }
       // public int Color { get; set; }
        public int SizeId { get; set; }
        public int ProductTypeId { get; set; }
        public string PhotoPath { get; set; }
        public double ItemWeight { get; set; }
        public int UnitId { get; set; }
        public int HSNId { get; set; }
        public double Minlevel { get; set; }
        public double MRP { set; get; }


        //public string UName { get; set; }
        //public int HSNId { get; set; }
        //public string HSNCode { get; set; }

        public DateTime CreatedDate { get; set; }
        public int BrandId { get; set; }
        public int ProductStatusId { get; set; }
        public int FinishId { get; set; }
        public string BrandName { get; set; }
        public string ProductStatusName { get; set; }
        public string MFName { get; set; }
        public double MaxLevel { get; set; }
        public int ThicknessId { get; set; }
        public string THName { get; set; }
        public string ItemCode { get; set; }
        public string ShortName { set; get; }
        public long NumericItemCode { set; get; }
        public int TissueOrBarrierId { set; get; }
        public int RangeId { set; get; }
        public int RCId { set; get; }
        public string TissueOrBarrierName { set; get; }
        public string RangeName { set; get; }
        public string RCName { set; get; }
        public int ProductPremiumTypeId { set; get; }
        public string ProductPremiumType { set; get; }
        public long RitemId { set; get; }
        public string RawMaterialCode { set; get; }
        public int IsPromotionalItem { set; get; }
        public long MasterFinishId { set; get; }
        public string MasterFinishName { set; get; }
        public string ProductUName { set; get; }
        public string ProductHSNCode { set; get; }
        public string ProductColorName { set; get; }
        //public string ProductColorName { set; get; }
        public int Color { set; get; }

        //public string ProductHSNCode { get; set; }
        //public string ProductUName { get; set; }
        //public string ProductColorName { get; set; }
        public string QRPrefix { get; set; }
        public int IsVerify { get; set; }
        public int VerifyBy { get; set; }
        public DateTime VerifyDate { get; set; }
    }
}
