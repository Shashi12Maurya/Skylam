using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.ProductPO.Models
{
    public class ProductPOChildModel
    {
        public long ProductPOChildId { get; set; }
        public long ProductPOId { get; set; }
        public long FItemId { get; set; }
        public double ProductPOQty { get; set; }
        public double ProductPORate { get; set; }
        public double ProductPOAmount { get; set; }
        public int SNo { get; set; }
        public double Qty { get; set; }
        public double Rate { get; set; }
        public double Amount { get; set; }
        public string Unit { get; set; }
        public string RDesc { get; set; }
        public long SupplierId { get; set; }

        public string HSNCode { get; set; }
        public int TaxId { get; set; }
        public double TaxPer { get; set; }
        public string TaxFullName { get; set; }
        public double IGSTPer { get; set; }
        public double IGSTAmt { get; set; }
        public double CGSTPer { get; set; }
        public double CGSTAmt { get; set; }
        public double SGSTPer { get; set; }
        public double SGSTAmt { get; set; }
        public double AmtAfterTax { get; set; }
        public double IGSTRate { set; get; }
        public double TotalQty { get; set; }
        public double TotalAmountRs { get; set; }
        public double TotalFreights { get; set; }



    }
}