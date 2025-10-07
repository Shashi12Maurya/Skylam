using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Costing.Models
{
    public class CostingModel
    {
        [Display(Name = "Finish")]
        public int ColorId { get; set; }
        public SelectList ColorList { set; get; }
        public long CostingID { get; set; }
        //[Display(Name ="Product")]
        //public long FitemID { get; set; }
        public double RMTotal { get; set; }
        [Display(Name = "Element Total : ")]
        public double ElementTotal { get; set; }
        public double Forwording { get; set; }
        public double Freight { get; set; }
        public double Packing { get; set; }
        public double Labour { get; set; }
        [Display(Name = "Costing Grand Total : ")]
        public double GrandTotal { get; set; }
        [Display(Name = "OH % : ")]
        public double OHPer { get; set; }
        public double OHPerAmt { get; set; }
        public double OHAmt { get; set; }
        [Display(Name = "Profit % : ")]
        public double ProfitPer { get; set; }
        public double ProfitPerAmt { get; set; }
        public double ProfitAmt { get; set; }
        [Display(Name = "Commission % : ")]
        public double ComPer { get; set; }
        public double ComPerAmt { get; set; }
        public double ComAmt { get; set; }

        [Display(Name = "Costing Price : ")]
        public double CostingPrice { get; set; }
        public double SEAFreight { get; set; }
        public double AIRFreight { get; set; }
        public double CostingAfterLabour { get; set; }
        public double CostingAfterTaxes { get; set; }
        public double ManDays { get; set; }
        //public string Sessionyear { get; set; }
        public int UserId { get; set; }
        public string Remark { get; set; }
        public int FormType { get; set; }
        [Display(Name = "Creation Date")]
        public DateTime CreationDate { get; set; }
        public int IdentifiedBy { get; set; }
        public double BomRMTotal { get; set; }
        [Display(Name = "BOM Grand Total : ")]
        public double BOMGrandTotal { get; set; }
        public double BOMOHPerAmt { get; set; }
        public double BomOHAmt { get; set; }
        public double BOMProfitPerAmt { get; set; }
        public double BomProfitAmt { get; set; }
        public double BomcomPerAmt { get; set; }
        public double BomComAmt { get; set; }
        public double BomCostingPrice { get; set; }
        public double BomAfterLabour { get; set; }
        public double BomAfterTax { get; set; }
        public double HighPer { get; set; }
        public double MedPer { get; set; }
        public double Lowper { get; set; }
        public double Increaseper { get; set; }
        public string FinishInHouse { get; set; }
        public string Coments { get; set; }

        public String RawMaterial { set; get; }
        [Display(Name = "RM Qty.")]
        public double Qty { set; get; }
        [Display(Name = "RM Unit")]
        public string Unit { set; get; }
        public double Rate { set; get; }
        public double CWAS { get; set; }
        public double CAfterWAS { get; set; }
        public double RMCAmount { get; set; }
        [Display(Name = "Costing RM Total : ")]
        public double RMCAmountTotal { get; set; }

        public double BOMWAS { get; set; }
        public double BOMAfterWas { get; set; }
        public double RMBAmount { get; set; }
        [Display(Name = "BOM RM Total : ")]
        public double RMBAmountTotal { get; set; }

        public SelectList RMCategoryList { set; get; }
        public SelectList RMSubCategoryList { set; get; }
        public SelectList RMList { set; get; }
        public SelectList RMListForChild { set; get; }

        [Display(Name = "RM SubCategory")]
        public int RMSubCategoryID { set; get; }
        [Display(Name = "RM Category")]
        public int RMCategoryID { set; get; }
        public long RItem_ID { set; get; }

        public SelectList ProductCategoryList { set; get; }
        public SelectList ProductSubCategoryList { set; get; }


        //public long MainProductId { set; get; }
        //public SelectList MainProductList { set; get; }

        public SelectList ProductCodeList { set; get; }

        [Display(Name = "4 Digit Code")]
        public long FitemID_copy { get; set; }
        public SelectList ProductCodeList_Copy { set; get; }

        [Display(Name = "Category")]
        public long ProductCategoryID { set; get; }
        [Display(Name = "Sub Category")]
        public long ProductSubCategoryID { set; get; }
        public string PhotoPath { get; set; }



        //Table CostingElementDetails 
        [Display(Name = "Costing Element")]
        public int CostingElementID { set; get; }
        public SelectList CElementCategoryList { set; get; }

        //Table CostingEl

        public double percent { set; get; }
        [Display(Name = "Element Amount")]
        public double CostingElementAmt { set; get; }
        //public double ElementTotal { set; get; }

        public int EditMode { get; set; }

        [Display(Name = "BOM Price : ")]
        public double BOMPrice { set; get; }

        [Display(Name = "Order No")]
        public long OrderMasterId { set; get; }
        public SelectList OrderNoList { set; get; }

        [Display(Name = "Reserve")]
        public double ReserveQty { get; set; }
        [Display(Name = "Current")]
        public int CurrentQty { get; set; }

        //BomOrder
        public string Code { set; get; }
        public string RMCode { set; get; }
        public string Full_Name { set; get; }


        public double RMQty { set; get; }
        public string RMQtyUnit { set; get; }

        public double RequiredQty { set; get; }
        public string RequiredQtyUnit { set; get; }

        public List<OrderBOMSUM> OrderBOMSUM { get; set; }

        //rmsupp
        public string SupplierName { set; get; }
        //public double SupplierID { set; get; }
        public int MinDays { set; get; }

        //workplan bom
        public SelectList PlanNoList { get; set; }
        [Display(Name = "WorkPlan No")]
        public long PlanId { get; set; }

        //ReserveStock Master 
        public long ReserveId { get; set; }
        public string ReserveNo { get; set; }
        public DateTime ReserveDate { get; set; }
        //[Display(Name = "Reserve Qty")]
        //public double ReserveQty { get; set; }
        [Display(Name = "Supplier")]
        public long SupplierId { get; set; }
        public SelectList SupplierList { set; get; }
        [Display(Name = "Raw Material")]
        public long RitemId { get; set; }
        [Display(Name = "Product")]
        public long FitemId { get; set; }
        [Display(Name = "Order")]
        public long OrderId { get; set; }
        public int ReserveStatus { get; set; }
        public string SessionYear { get; set; }
        //public int UserId { get; set; } 

        public double StockQty { get; set; }

        [Display(Name = "Size")]
        public int SizeId { get; set; }
        public string SizeName { get; set; }
        public SelectList SizeList { set; get; }
        public SelectList SizeListOfProduct { set; get; }
        //Costing Currency Details


        public string ProductCategoryName { get; set; }
        public string ProductSubCategoryName { get; set; }
        public int EditCosting { get; set; }
        //public string Code { get; set; }
        //Copy Costing

        [Display(Name = "Category")]
        public long CopyProductCategoryID { set; get; }
        [Display(Name = "Sub Category")]
        public long CopyProductSubCategoryID { set; get; }
        [Display(Name = "Product")]
        public long CopyFitemID { get; set; }

        [Display(Name = "Size")]
        public int CopySizeId { get; set; }
        public string CopySizeName { get; set; }

        public string CopyProductCategoryName { get; set; }
        public string CopyProductSubCategoryName { get; set; }

        public SelectList CopySizeList { set; get; }
        public SelectList CopyProductCodeList { set; get; }
        public SelectList CopyProductCategoryList { set; get; }
        public SelectList CopyProductSubCategoryList { set; get; }

        //Component
        public long CostingRMId { get; set; }
        [Display(Name = "Component")]
        public int Comp_Id { get; set; }
        [Display(Name = "Component")]
        public string Comp_Name { get; set; }
        public SelectList ComponentList { get; set; }
        public double Length { get; set; }
        public double Breadth { get; set; }
        public double Height { get; set; }
        public int CompQty { get; set; }
        public double Area { get; set; }
        [Display(Name = "TotalArea(Sq.inch)")]
        public double TotalArea_Sqinch { get; set; }
        [Display(Name = "TotalArea(Sq.ft)")]
        public double TotalArea_Sqft { get; set; }

        [Display(Name = "Group")]
        public int CompGroupId { get; set; }
        public SelectList CompGroupList { get; set; }
        public string CompGroupName { get; set; }
        [Display(Name = "Total No of Comp")]
        public double TotalNoofComp { get; set; }


        //Table costingcomponent


        public int IsComponent { get; set; }
        public bool ChkIsComponent { get; set; }

        public SelectList BuyerList { get; set; }
        [Display(Name = "Buyer")]
        public long BuyerID { get; set; }
        public bool ChkCreationDate { get; set; }
        public int ChkCreationDateInt { get; set; }

        //Search Date From
        public bool ChkUpdationDateFrom { get; set; }
        public int ChkUpdationDateFromInt { get; set; }
        [Display(Name = "Updation From")]
        public DateTime UpdationDateFrom { set; get; }
        //Search Date To
        public bool ChkUpdationDateTo { get; set; }
        public int ChkUpdationDateToInt { get; set; }
        [Display(Name = "Updation To")]
        public DateTime UpdationDateTo { set; get; }

        public List<CostingRMComponentModel> CostingRMComponentModel { get; set; }
        public List<CostingCurrencyModel> CostingCurrencyModel { get; set; }
        public List<CostingElModel> CostingElModel { get; set; }
        public List<CostingRMModel> CostingRMModel { get; set; }
        public List<CostingSizeRMModel> CostingSizeRMModel { get; set; }

        [Display(Name = "Price in USD :")]
        public double PriceInUSD { set; get; }

        [Display(Name = "USD Conversion Rate:")]
        public double USDConversionRate { set; get; }

        public SelectList ProcessList { set; get; }
        public int ProcessID { get; set; }

        // RMCombo
        public string ComboName { get; set; }
        public long RMComboID { get; set; }
        public DateTime ComboDate { get; set; }
        public DateTime EntryDate { get; set; }
        public int ComboType { get; set; }
        public SelectList ComboTypeList { get; set; }
        public int Combo { get; set; }
        public SelectList ComboList { get; set; }
        public string[] FitemidList { get; set; }

        [Display(Name = "Current USD Rate :")]
        public double CurrentUSDRate { set; get; }

        [Display(Name = "CurrentUSDValue:")]
        public double CurrentUSDValue { set; get; }

        [Display(Name = "Product & Size")]
        public int ProductMultipleSizeId { get; set; }
        public SelectList ProductMultipleSizeList { get; set; }

        public SelectList ReviewList { get; set; }
        public long ReviewID { get; set; }
        [Display(Name = "Tax Amount Total : ")]
        public double TaxAmountTotal { get; set; }
        [Display(Name = "Tax Per%: ")]
        public double TAPer { get; set; }
        public double TAPerAmt { get; set; }
        // public double TPAmt { get; set; }
        //public double BomTPAmt { get; set; }

        public int ReviewStatus { get; set; }

        [Display(Name = "Actual Price in USD :")]
        public double ActualPriceInUSD { set; get; }
        public int SenstiveStatus { get; set; }

        public string OrderNo { get; set; }
        public string BuyerCode { get; set; }
        [Display(Name = "Product & Size")]
        public int MultipleProductId { get; set; }
        public SelectList MultipleProductList { get; set; }
        [Display(Name = "Finish")]
        public int CopyColorId { get; set; }
        public SelectList CopyColorList { set; get; }
    }

    public class CostingSizeRMModel
    {
        public long CostingSizeRMId { get; set; }
        public long FitemId { get; set; }
        public int SizeId { get; set; }
        public long CostingID { get; set; }
        public long RItemID { get; set; }
        public double RMQty { get; set; }
        public double CWAS { get; set; }
        public double CAfterWAS { get; set; }
        public double RMPrice { get; set; }
        public double RMCAmount { get; set; }
        public double BOMWAS { get; set; }
        public double BOMAfterWas { get; set; }
        public double RMBAmount { get; set; }
        public int SerialNo { get; set; }
        public int IsComponent { get; set; }
        public long SupplierId { get; set; }
        public string Remark { get; set; }
        public string USName { get; set; }

        public long CompID { get; set; }
        public int CompQty { get; set; }
        public int CompGroupId { get; set; }
        public SelectList ComponentList { get; set; }
        public SelectList SupplierList { set; get; }
        public SelectList CompGroupList { get; set; }
        public int ProcessID { get; set; }
        public string ProcessName { get; set; }
        public SelectList ProcessList { set; get; }
        public string RMCode { get; set; }
        public string CompName { get; set; }
        public string SizeName { get; set; }
        public int ColorId { get; set; }

    }
}