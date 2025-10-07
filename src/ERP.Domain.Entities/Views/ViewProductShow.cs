using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductShow
    {
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string ItemCode { get; set; }
        public string TypeOfSample { get; set; }
        public string Quality { get; set; }
        public int Color { get; set; }
        public string Quantity { get; set; }
        public string Size { get; set; }
        public string Finish { get; set; }
        public string PhotoPath { get; set; }
        public string ProductSubCategoryName { get; set; }
        public long ProductSubCategoryID { get; set; }
        public string ProductCategoryName { get; set; }
        public long FitemId { get; set; }
        public int ItOrCat { get; set; }
        public DateTime PartyDate { get; set; }
        public string GroupName { get; set; }
        public double ItemWeight { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string SubCode { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string Supplier { get; set; }
        public string SupplierContact { get; set; }
        public string Customer { get; set; }
        public string CustomerContact { get; set; }
        public DateTime? ReqDelivery { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string Office { get; set; }
        public string Unit { get; set; }
        public string ColorDesc { get; set; }
        public string OtherAttachment { get; set; }
        public int? FinishStatus { get; set; }
        public double ProductionTime { get; set; }
        public string Length { get; set; }
        public string Width { get; set; }
        public string Height { get; set; }
        public double ManDays { get; set; }
        public DateTime? ActualDispatchDate { get; set; }
        public string MessageStatus { get; set; }
        public int SizeGroupId { get; set; }
        public int SizeId { get; set; }
        public double Price { get; set; }
        public long ProductCategoryID { get; set; }
        public long NumericItemCode { get; set; }
        public string Suffix { get; set; }
        public string CodeAlias { get; set; }
        public string PartyCode { get; set; }
        public string Barcode { get; set; }
        public string Logo { get; set; }
        public int StyleId { get; set; }
        public long RitemId { get; set; }
        public string Full_Name { get; set; }
        public long SubCategoryID { get; set; }
        public string SubCategoryName { get; set; }
        public string RitemName { get; set; }
        public string RitemCode { get; set; }
        public int ProductTypeId { get; set; }
        public string ProductTypeName { get; set; }
        public int IsActive { get; set; }
        public int IsOpenForAll { get; set; }
        public string Thickness { get; set; }
        public string GSM { set; get; }
        public int HSNId { get; set; }
        public int ProductStatusId { set; get; }
        public string ProductStatusName { set; get; }
        public string ProductHSNCode { set; get; }
        public int ProductTaxId { set; get; }
        public string ProductTaxName { set; get; }
        public double ProductTaxPer { set; get; }
        public string ProductTaxFullName { set; get; }
        public string ProductColorName { set; get; }

        public double POPL { set; get; }
        public long CurrentStock { set; get; }
    }
}
