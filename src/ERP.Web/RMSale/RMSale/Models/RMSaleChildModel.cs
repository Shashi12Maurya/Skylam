using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP.Web.Areas.RMSale.Models
{
    public class RMSaleChildModel
    {
        public long RMSaleMasterId { get; set; }
        public long RMSaleChildId { get; set; }
        [Display(Name = "RM")]  
        public long RItemId { get; set; }
        [Display(Name = "Supplier")]
        public long SupplierId { get; set; }
        [Display(Name = "Rack")]
        public long RackId { get; set; }
        [Display(Name = "Lot No")]
        public int LotId { get; set; }
        [Display(Name = "Lot No")]
        public string LotNo { get; set; }
        [Display(Name = "Current Stock")]
        public double CurrentStock { get; set; }
        public double Rate { get; set; }

        [Display(Name = "Qty.")]
        public double RMSaleQty { set; get; }
        public double Amount { get; set; }

        [Display(Name = "HSN")]
        public string HSNCode { get; set; }
        public string TaxFullName { get; set; }
        public double TaxPer { get; set; }
        public double IGSTPer { get; set; }
        public double CGSTPer { get; set; }
        public double SGSTPer { get; set; }
        [Display(Name = "Tax")]
        public int TaxId { get; set; }
        public SelectList TaxList { get; set; }
        public double SGSTAmt { get; set; }
        public double CGSTAmt { get; set; }
        public double IGSTAmt { get; set; }
        public double AmtAfterTax { get; set; }
    }
}