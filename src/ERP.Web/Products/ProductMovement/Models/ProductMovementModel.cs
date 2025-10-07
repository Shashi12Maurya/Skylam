using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Dispatch.Models
{
    public class ProductMovementModel
    {
		
		public DateTime DispatchCompleteDate { get; set; }
		[Display(Name = "Master Code")]
		public string ItemCode { get; set; }
		[Display(Name = "Product")]
		public long FitemId { get; set; }
		public int Quantity { get; set; }
		[Display(Name = "Code")]
		public string Code { get; set; }
		public string ProductCategoryName { get; set; }
		public string ProductSubCategoryName { get; set; }
		public long MasterBelongTo { get; set; }
		public long BelongTo { get; set; }
		[Display(Name = "Master Code")]
        public long ItemCodeId { set; get; }
        public SelectList ItemCodeList { get; set; }
       
        public bool ChkDispatchCompleteDateFrom { get; set; }
        public int ChkCompleteDateFromInt { get; set; }
        public bool ChkDispatchCompleteDateTo { get; set; }
        public int ChkCompleteDateIntTo { get; set; }
        [Display(Name = "Date From")]
        public DateTime DispatchCompleteDateFrom { set; get; }
        [Display(Name = "Date To")]
        public DateTime DispatchCompleteDateTo { set; get; }
		public SelectList ProductList { get; set; }
        public SelectList CategoryList { get; set; }
        public SelectList SubCategoryList { get; set; }

        [Display(Name = "Category")]
        public long CategoryId { get; set; }
      
        [Display(Name = "Sub Category")]
        public long SubCategoryId { get; set; }
        [Display(Name = "No. of past days")]
        public int NoOfPastDays { get; set; }
        [Display(Name = "No. of articles")]
        public int NoOfArticles { get; set; }
    }
    
}