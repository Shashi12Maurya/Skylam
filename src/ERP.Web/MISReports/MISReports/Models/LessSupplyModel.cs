using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.LessSupply.Models
{
    public class LessSupplyModel
    {
        [Display(Name = "Category")]
        public long FItemCategory_ID { set; get; }

        [Display(Name = "SubCategory")]
        public long FItemSubCategory_ID { set; get; }
        [Display(Name = "Product")]
        public long FItemId { set; get; }
        [Display(Name = "Buyer")]
        public long BuyerId { get; set; }
        [Display(Name = "Order")]
        public long OrderMasterID { set; get; }
        [Display(Name = "Master Code")]
        public string MasterCode { set; get; }
        [Display(Name = "Master Code")]
        public long ItemCodeId { set; get; }
        public bool ChkOrderDateFrom { get; set; }
        public bool ChkOrderDateTo { get; set; }
        public int ChkOrderDateFromInt { get; set; }
        public int ChkOrderDateToInt { get; set; }
        public bool Chkorderdateto { get; set; }
        public int ChkOrderDateIntto { get; set; }
        [Display(Name = "Order From")]
        public DateTime OrderDateFrom { set; get; }
        [Display(Name = "Order To")]
        public DateTime OrderDateTo { set; get; }
        public SelectList FitemCategoryList { set; get; }
        public SelectList FitemSubCategoryList { set; get; }
        public SelectList PartyList { set; get; }
        public SelectList ProductCodeList { get; set; }
        public SelectList OrderNoList { get; set; }
        public SelectList ItemCodeList { get; set; }
    }
    }
   