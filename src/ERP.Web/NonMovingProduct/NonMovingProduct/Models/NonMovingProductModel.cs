using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.NonMovingProduct.Models
{
    public class NonMovingProductModel
    {
        [Display(Name = "No Of Days")]
        public int NoOfDays { get; set; }
   
    }
}