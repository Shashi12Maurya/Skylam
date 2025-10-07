
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP.Web.Areas.ProductHSN.Models
{
    public class ProductHSNModel
    {
        public int ProductHSNId { get; set; }
        public string ProductHSNCode { get; set; }
        public int ProductTaxId { get; set; }
        public SelectList ProductTaxList { set; get; }
        public string  Remark { get; set; }
    }
}