using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.ProductCategory.Models
{
    public class ProductIssueToSampleModel
    {
        public long ProductIssuetToSampleId { get; set; } 
        public DateTime ProductIssuetToSampleDate { get; set; }
        [Display(Name = "To")]
        public string ToName { get; set; } 
        public string Remark { get; set; }
        [Display(Name = "QR Code")]
        public string QRCode { get; set; }
        [Display(Name = "Product")]
        public long ProductId { get; set; } 
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        [Display(Name = "User")]
        public int UserId { get; set; } 
        public int Quantity { get; set; }
        public bool ChkProductIssuetToSampleDateFrom { get; set; }
        public int ChkProductIssuetToSampleDateFromInt { get; set; }
        [Display(Name = "Date From")]
        public DateTime ProductIssuetToSampleDateFrom { set; get; }
        //Search Date To
        public bool ChkProductIssuetToSampleDateTo { get; set; }
        public int ChkProductIssuetToSampleDateToInt { get; set; }
        [Display(Name = "Date To")]
        public DateTime ProductIssuetToSampleDateTo { set; get; }
        public SelectList ProductList { set; get; } 
        public SelectList UserList { set; get; }
        public string Code { get; set; }
        public int IssueType { get; set; }

        public SelectList IssueTypeList { get; set; }
    }
}