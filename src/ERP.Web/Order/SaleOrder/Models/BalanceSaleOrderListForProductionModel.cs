using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.SaleOrder.Models
{
    public class BalanceSaleOrderListForProductionModel
    {

        public long OrderMasterId { get; set; }
        public long ProductId { get; set; }
        [Display(Name = "Dispatch Qty")]
        public int DispatchQty { get; set; }
        [Display(Name = "Order Qty")]
        public int OrderQty { get; set; }
        [Display(Name = "Order No.")]
        public string OrderNo { get; set; }
        [Display(Name = "Code")]
        public string Code { get; set; }
        [Display(Name = "Balanace For Dispatch.")]
        public int BalanaceForDispatch { get; set; }  
        public SelectList OrderNoList { get; set; } 
        public SelectList ProductCodeList { get; set; }
        public SelectList FitemCategoryList { get; set; }
        public SelectList FitemSubCategoryList { get; set; }

        public long Belongto { get; set; }
        [Display(Name = "Category")]
        public long FItemCategory_ID { set; get; }
        public string FItemCategory { set; get; }

        [Display(Name = "SubCategory")]
        public long FItemSubCategory_ID { set; get; }
        public string FItemSubCategory { set; get; }
        //04-11-24
        [Display(Name = "Thickness")]
        public int ThicknessId { set; get; }
        [Display(Name = "Master Code")]
        public string MasterCode { set; get; }
        [Display(Name = "Master Code")]
        public long ItemCodeId { set; get; }
        public SelectList ItemCodeList { get; set; }
        public SelectList FinishsList { set; get; }
        public SelectList ThicknessList { set; get; }
        public string THName { get; set; }
        [Display(Name = "Master Finish")]
        public int FinishId { get; set; }
        public string MFName { get; set; }
        public int Color { set; get; }
        public SelectList ColorList { set; get; }

    }
}
