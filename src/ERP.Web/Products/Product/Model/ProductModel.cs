//using ERP.Web.Areas.Component.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Product.Models
{
    public class ProductModel
    {
        // FItem_Id, Name, ShortName, StartWith, Code, Sub_Code, Description, BelongTo, It_OR_Cat,
        public int FItem_Id { set; get; }
        [Display(Name = "Product")]
        public long FItemId { set; get; }
        public string Name { set; get; }
        [Display(Name = "Short Code")]
        public string ShortName { set; get; }
        public int StartWith { set; get; }
        [Display(Name = "Product Code")]
        public string Code { set; get; }
        public string Sub_Code { set; get; }
        public string Description { set; get; }
        public int BelongTo { set; get; }
        public int It_OR_Cat { set; get; }

        // ItemCode, Created_Date, Updated_Date, Created_By, Updated_By, Order_No, TypeOfSample, 
        public string ItemCode { set; get; }

        [Display(Name = "Created Date")]
        public DateTime Created_Date { set; get; }

        [Display(Name = "Updated Date")]
        public DateTime Updated_Date { set; get; }

        [Display(Name = "Order By")]
        public string Created_By { set; get; }

        [Display(Name = "Updated By")]
        public string Updated_By { set; get; }

        [Display(Name = "Sample Order")]
        public string Order_No { set; get; }

        [Display(Name = "Type Of Sample")]
        public string TypeOfSample { set; get; }

        // Supplier, SupplierContact, Customer, CustomerContact, Req_Delivery, Delivery_Date, Office,
        public string Supplier { set; get; }
        public string SupplierContact { set; get; }
        public string Customer { set; get; }
        public string CustomerContact { set; get; }

        [Display(Name = "Req Delivery")]
        public DateTime Req_Delivery { set; get; }

        [Display(Name = "Delivery Date")]
        public DateTime Delivery_Date { set; get; }
        public double Office { set; get; }

        //Unit, Quality, Designer, Design_Desc, Color, Color_Desc, Quantity, Size, Hangtags, Sticker,
        public string Unit { set; get; }
        public string Quality { set; get; }
        public string Designer { set; get; }
        public string Design_Desc { set; get; }
        public int Color { set; get; }
        public string Color_Desc { set; get; }
        public string Quantity { set; get; }
        public string Size { set; get; }
        public string Hangtags { set; get; }
        public string Sticker { set; get; }

        //Backing, Stitching, Trimming, Sketch, Lining, Labels, Care_Labels, Note, OtherAttachment, 
        public string Backing { set; get; }
        public string Stitching { set; get; }
        public string Trimming { set; get; }
        public string Sketch { set; get; }
        public string Lining { set; get; }
        public string Labels { set; get; }
        [Display(Name = "Care Labels")]
        public string Care_Labels { set; get; }
        public string Note { set; get; }
        public string OtherAttachment { set; get; }

        //Embossment, Price, Session_year, UserID, Finish_Status, Finish, Production_Time, Length, Width,
        public string Embossment { set; get; }
        public double Price { set; get; }
       // public string Session_year { set; get; }
       // public string UserID { set; get; }
        public string Finish_Status { set; get; }
        [Display(Name = "Finish")]
        public int FinishId { set; get; }
        public string Finish { set; get; }
        public string Production_Time { set; get; }
        public int Length { set; get; }
        //public int Width { set; get; }
        public string Width { set; get; }
        public string PRDWidth { set; get; }

        //Height, ManDays, ActualDispatchDate, Message_status, Wash, Wax, Lining_Colour, Treatment,
        public int Height { set; get; }
        public int ManDays { set; get; }
        public DateTime ActualDispatchDate { set; get; }
        public int Message_status { set; get; }
        public string Wash { set; get; }
        public string Wax { set; get; }

        public string Paper1 { set; get; }
        public string Paper2 { set; get; }
        public string Color2 { set; get; }
        public string Print { set; get; }
        public string Thickness { set; get; }

        [Display(Name = "Lining Colour")]
        public string Lining_Colour { set; get; }
        public int Treatment { set; get; }

        //Treatment_Name, Item_Weight, Item_Invoice_Name, Item_Invoice_Code, Group_Name, By_Refrence, 
        public string Treatment_Name { set; get; }

        [Display(Name = "Item Weight (Kg)")]
        public double Item_Weight { set; get; }

        public string Item_Invoice_Name { set; get; }
        public string Item_Invoice_Code { set; get; }

        [Display(Name = "Item Group")]
        public string Group_Name { set; get; }
        public string By_Refrence { set; get; }

        //Size_Group_Id, Size_Id, Party_Date
        public string Size_Group_Id { set; get; }
        [Display(Name = "Size")]
        public int Size_Id { set; get; }
        [Display(Name = "Product Type")]
        public int ProductTypeId { get; set; }
        public SelectList ProductTypeList { set; get; }

        [Display(Name = "Party Date")]
        public DateTime Party_Date { set; get; }

        [Display(Name = "Category")]
        public long FItemCategory_ID { set; get; }
        public string FItemCategory { set; get; }

        [Display(Name = "SubCategory")]
        public long FItemSubCategory_ID { set; get; }
        public string FItemSubCategory { set; get; }

        [Display(Name = "Photo")]
        public string PhotoPath { set; get; }

        public SelectList FitemCategoryList { set; get; }
        public SelectList FitemSubCategoryList { set; get; }
        public SelectList IssuedByList { set; get; }
        public SelectList PartyList { set; get; }
        public SelectList DesignerList { set; get; }
        public SelectList GroupList { set; get; }
        public SelectList ProductSizeList { set; get; }
        public SelectList StickerList { set; get; }
        public SelectList TrimmimgList { set; get; }
        public SelectList LinningList { set; get; }
        public SelectList LinningColorList { set; get; }
        public SelectList CarelabelsList { set; get; }
        public SelectList Paper1List { set; get; }
        public SelectList Paper2List { set; get; }
        public SelectList Color2List { set; get; }
        public SelectList PrintList { set; get; }
        public SelectList EmbossmentList { set; get; }
        public SelectList ThicknessList { set; get; }
        public SelectList WaxList { set; get; }
        public SelectList WashList { set; get; }
        public SelectList QualityList { set; get; }
        public SelectList HandtagList { set; get; }
        public SelectList StitchingList { set; get; }
        public SelectList LabelsList { set; get; }
        public SelectList ColorList { set; get; }
        public SelectList FinishsList { set; get; }
        public SelectList BackingList { set; get; }
        public SelectList ProductCodeList { get; set; }
        public SelectList ProductList { get; set; }
        public SelectList IsActiveList { get; set; }
        public SelectList IsOpenForAllList { get; set; }
        public SelectList UnitList { get; set; }
        public SelectList WidthList { get; set; }
        public SelectList PRDWidthList { get; set; }

        [Display(Name = "Numeric Code")]
        public long NumericItemCode { get; set; }
        public string Suffix { get; set; }
        [Display(Name = "Code Alias")]
        public string CodeAlias { get; set; }
        [Display(Name = "Party Code")]
        public string PartyCode { get; set; }
        public string Barcode { get; set; }
        public string Logo { get; set; }

        [Display(Name = "Style")]
        public int StyleId { get; set; }
        public SelectList StyleList { get; set; }

        [Display(Name = "Leather SubCat")]
        public long RMSCatId { get; set; }
        public SelectList RMSCatList { get; set; }

        [Display(Name = "Leather")]
        public long RitemId { get; set; }
        public SelectList RMList { get; set; }   //Leather

        [Display(Name = "Component")]
        public int CompId { get; set; }
        public string CompName { get; set; }
        public string ShortCode { get; set; }
        public SelectList ComponentList { get; set; }
        public string DWGNo { get; set; }
        public string PartCode { get; set; }
        public string MAT { get; set; }
        public double Weight { get; set; }
        public string Recovery { get; set; }
        public string SheetThikness { get; set; }
        public string SurfaceTreatment { get; set; }
        public int Qty { get; set; }
        public string Remark { get; set; }
        public long PartID { get; set; }
        public DateTime EntryDate { get; set; }
        public int UserId { get; set; }
        public string SessionYear { get; set; }
        public string HSNCode { get; set; }
        public string CLName { get; set; }
        public string ProductTypeName { get; set; }
        [Display(Name = "Component Type")]
        public int ComponentTypeID { get; set; }
        public string ComponentTypeName { get; set; }
        public SelectList ComponentTypeList { get; set; }

        public int EditMode { set; get; }



        //product file
        public List<ProductFileModel> ProductFileModel { get; set; }
        public string FileUploadMessage { get; set; }

        //sample rm
        public List<SampleRMModel> SampleRMModel { get; set; }

        [Display(Name = "RM Category")]
        public long RawMaterialCatId { get; set; }
        public SelectList RawMaterialCatList { get; set; }

        [Display(Name = "RM SubCategory")]
        public long RawMaterialSCatId { get; set; }
        public SelectList RawMaterialSCatList { get; set; }

        [Display(Name = "RawMaterial")]
        public long RawMaterialId { get; set; }
        public SelectList RawMaterialList { get; set; }

        public string ProductCategoryName { get; set; }
        public string ProductSubCategoryName { get; set; }

        //productmultiplecolor
        //public List<ProductMultipleColorModel> ProductMultipleColorModel { get; set; }

        //productmultiplesize
        public List<ProductMultipleSizeModel> ProductMultipleSizeModel { get; set; }

        //productprocess
        public List<ProductProcessModel> ProductProcessModel { get; set; }
        //sole and zipper
        public SelectList SoleList { set; get; }
        public SelectList ZipperList { get; set; }

        public long ZipperId { get; set; }
        [Display(Name = "Zipper")]
        public string ZipperName { get; set; }
        [Display(Name = "Sole")]
        public long SoleId { get; set; }
        [Display(Name = "Sole")]
        public string SoleName { get; set; }
        [Display(Name = "Buyer")]
        public long BuyerId { get; set; }
        public int IsActive { get; set; }
        public int IsOpenForAll { get; set; }
        public int Online_Transfer { get; set; }

        //Search Date From
        public bool ChkCreateDateFrom { get; set; }
        public int ChkCreateDateFromInt { get; set; }
        [Display(Name = "Create From")]
        public DateTime CreateDateFrom { set; get; }
        //Search Date To
        public bool ChkCreateDateTo { get; set; }
        public int ChkCreateDateToInt { get; set; }
        [Display(Name = "Create To")]
        public DateTime CreateDateTo { set; get; }

        public string Fabric1 { set; get; }
        public string Fabric2 { set; get; }
        public SelectList Fabric1List { set; get; }
        public SelectList Fabric2List { set; get; }

        [Display(Name = "Construction")]
        public string ConstrnName { get; set; }
        public SelectList ConstructionList { set; get; }

        [Display(Name = "Gender")]
        public int GenderId { get; set; }
        public SelectList GenderList { set; get; }

        [Display(Name = "Heel")]
        public string HeelName { get; set; }
        public SelectList HeelList { set; get; }

        [Display(Name = "GSM")]
        public string GSMName { get; set; }
        public SelectList GSMList { set; get; }

        [Display(Name = "Document Type")]
        public int DocumentTypeId { set; get; }
        public SelectList DocumentTypeList { set; get; }

        [Display(Name = "Process")]
        public int ProcessId { set; get; }
        [Display(Name = "Process")]
        public string ProcessName { get; set; }

        //product file
        public List<ProductProcessPicturesModel> ProductProcessPicturesModel { get; set; }
        //public List<ComponentModel> ComponentModel { get; set; }

        public List<ProductQCModel> ProductQCModel { get; set; }

        [Display(Name = "Material For")]
        public int IsSizeRun { get; set; }
        public SelectList MaterialForList { set; get; }

        [Display(Name = "Sample Code")]
        public string SampleCode { get; set; }

        [Display(Name = "HSN")]
        public int HSNId { get; set; }
        public SelectList HSNList { set; get; }
        public int Uid { get; set; }
        [Display(Name = "MRP")]
        public double MRP { set; get; }
        [Display(Name = "Min Level")]
        public double Minlevel { get; set; }

        [Display(Name = "Brand")]
        public int BrandId { set; get; }
        [Display(Name = "Brand Name")]
        public string BrandName { get; set; }
        public SelectList BrandList { set; get; }

        [Display(Name = "Status")]
        public int ProductStatusId { set; get; }
        [Display(Name = "Status Name")]
        public string ProductStatusName { get; set; }
        public SelectList ProductStatusList { set; get; }
        [Display(Name = "Max Level")]
        public double MaxLevel { get; set; }
        [Display(Name = "Thickness")]
        public int ThicknessId { set; get; }
        [Display(Name = "Master Code")]
        public string MasterCode { set; get; }
        [Display(Name = "Master Code")]
        public long ItemCodeId { set; get; }
        public SelectList ItemCodeList { get; set; }
        public string ProductSizeName { get; set; }
        [Display(Name = "Tissue/Barrier")]
        public int TissueOrBarrierId { get; set; }
        public String TissueOrBarrierName { get; set; }
        public SelectList TissueOrBarrierList { get; set; }
        [Display(Name = "Range")]
        public int RangeId { get; set; }
        public string RangeName { get; set; }
        public SelectList RangeList { get; set; }
        [Display(Name = "RC")]
        public int RCId { get; set; }
        public string RCName { get; set; }
        public SelectList RCList { get; set; }
        [Display(Name = "Product Premium")]
        public int ProductPremiumTypeId { get; set; }
        [Display(Name = "Product Premium Type")]
        public string ProductPremiumType { get; set; }
        [Display(Name = "Raw Material")]
        public long RItem_ID { set; get; }

        [Display(Name = "Raw Material Code")]
        public string RawMaterialCode { set; get; }
        public SelectList ProductPerineumList { set; get; }
        public string MFName { get; set; }
    }
}