using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Xml.Linq;

namespace ERP.Web.Areas.Models
{
    public class MISReportsModel
    {
        #region ProductStockOfAllUnit
        [Display(Name = "Product")]
        public long ProductId { set; get; }
        public SelectList ProductList { set; get; }
        [Display(Name = "Grade")]
        public string GradeCode { get; set; }
        public SelectList GradeCodeList { get; set; }
        [Display(Name = "Category")]
        public long CategoryId { get; set; }
        public SelectList CategoryList { get; set; }
        [Display(Name = "Sub Category")]
        public long SubCategoryId { get; set; }
        public SelectList SubCategoryList { get; set; }
        [Display(Name = "Product Status")]
        public long ProductStatusId { get; set; }
        public SelectList ProductStatusList { get; set; }
        [Display(Name = "Brand")]
        public long BrandId { get; set; }
        public SelectList BrandList { get; set; }
        [Display(Name = "Finish")]
        public long FinishId { get; set; }
        public SelectList FinishList { get; set; }
        [Display(Name = "Thickness")]
        public int ThicknessId { set; get; }
        public SelectList ThicknessList { set; get; }
        [Display(Name = "Stock")]
        public int Stock { get; set; }
        public SelectList StockList { set; get; }
        [Display(Name = "Master Code")]
        public long ItemCodeId { set; get; }
        public SelectList ItemCodeList { get; set; }
        [Display(Name = "Master Finish")]
        public long MasterFinishId { set; get; }
        public SelectList MasterFinishList { get; set; }
        [Display(Name = "Units")]
        public long AllUnitId { set; get; }
        public SelectList AllUnitList { get; set; }
        public int ChkAsOnDateInt { set; get; }
        public bool ChkAsOnDate { set; get; }
        [Display(Name = "As on Date")]
        public DateTime AsOnDate { set; get; }
        [Display(Name = "Date From")]
        public DateTime CreateDateFrom { set; get; }
        [Display(Name = "Date To")]
        public DateTime CreateDateTo { set; get; }
        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public bool ChkDateTo { get; set; }
        public int ChkDateIntTo { get; set; }
        [Display(Name = "Batch No")]
        public string BatchNo { get; set; }
        public string Code { get; set; }
        [Display(Name = "No Of Days")]
        public int NoofDays { get; set; }
        [Display(Name = "Buyer")]
        public long BuyerId { get; set; }
        public SelectList BuyerList { get; set; }

        [Display(Name = "Comp. Dt. From")]
        public DateTime DispatchCompleteDateFrom { set; get; }
        [Display(Name = "Comp. Dt. To")]
        public DateTime DispatchCompleteDateTo { set; get; }
        public bool ChkDispatchCompleteDateFrom { get; set; }
        public bool ChkDispatchCompleteDateTo { get; set; }

        [Display(Name = "Date From")]
        public DateTime DateFrom { set; get; }
        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }
        [Display(Name = "Order No.")]
        public long OrderId { get; set; }
        public SelectList OrderNoList { get; set; }

        [Display(Name = "Employee")]
        public long EmployeeId { get; set; }
        public SelectList EmployeeList { get; set; }
    }
    #endregion
}
