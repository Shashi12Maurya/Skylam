using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web
{
    public class SaleMonthCategoryWiseModel
    {
		[Display(Name = "Category")]
		public long FItemCategory_ID { set; get; }
		public string FItemCategory { set; get; }

		[Display(Name = "Sub Category")]
		public long FItemSubCategory_ID { set; get; }
		public string FItemSubCategory { set; get; }
		[Display(Name = "Month")]

        public int MonthId { get; set; }
        public int Quantity { get; set; }
        [Display(Name = "Year")]
        public int Year { get; set; }
      
        public string Monthname { get; set; }
        public SelectList FitemCategoryList { set; get; }
        public SelectList FitemSubCategoryList { set; get; }
        public SelectList MonthList { get; set; }
        public SelectList YearList { get; set; }
       

	}
}