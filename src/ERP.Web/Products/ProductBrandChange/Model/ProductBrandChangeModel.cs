using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Models
{
    public class ProductBrandChangeModel
    {
        public long ProductBrandChangeId { get; set; }
        [Display(Name = " From Product")]
        public long FromProductId { get; set; }
        [Display(Name = "No. Of Sheet")]
        public int NumberOfSheet { get; set; }        
        public DateTime EntryDate { get; set; }        
        public string SessionYear { get; set; }
        [Display(Name="User")]
        public int UserId { get; set; }
       
        [Display(Name = "Current Stock")]
        public int Quantity { get; set; }
        [Display(Name = "To Product")]
        public long ToProductId { get; set; }
        public SelectList ProductList { set; get; }
        public SelectList ProductBrandList { set; get; }
        public string ProductName {  get; set; }
        public string Name { get; set; }
        public string UserName {  get; set; }
        public SelectList UserList { set; get; }

        public bool ChkEntryDateFrom { get; set; }
        public int ChkEntryDateFromInt { get; set; }
        [Display(Name = "Date From")]
        public DateTime EntryDateFrom { set; get; }
        //Search Date To
        public bool ChkEntryDateTo { get; set; }
        public int ChkEntryDateToInt { get; set; }
        [Display(Name = "Date To")]
        public DateTime EntryDateTo { set; get; }
        //add 18-10-24
        [Display(Name = "Current Stock")]
        public long CurrentStock { get; set; }
        [Display(Name = "Grade")]
        public string GradeCode { get; set; }
        public SelectList GradeCodeList { get; set; }
        public string QRCode { get; set; }
        [Display(Name = "Brand")]
        public int BrandId { get; set; }
        public SelectList BrandList { get; set; }
    }
}