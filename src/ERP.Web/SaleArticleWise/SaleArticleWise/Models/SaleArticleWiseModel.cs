using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.SaleArticleWise.Models
{
    public class SaleArticleWiseModel
    {
        
        [Display(Name = "Buyer")]
        public long BuyerId { get; set; }

        [Display(Name = "Category")]
        public long CategoryId { get; set; }
   
        [Display(Name = "Month")]

        public int MonthId { get; set; }
        [Display(Name = "Year")]
        public int Year { get; set; }

        public string Monthname { get; set; }
        public long SubCategoryId { get; set; }
        public SelectList SubCategoryList { get; set; }
        public SelectList PartyList { get; set; }
        public SelectList MonthList { get; set; }
        public SelectList YearList { get; set; }
        public SelectList CategoryList { get; set; }
    }
   
}