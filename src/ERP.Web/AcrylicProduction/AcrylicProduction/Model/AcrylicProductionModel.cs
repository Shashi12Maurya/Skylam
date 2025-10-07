using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.AcrylicProduction.Models
{
    public class AcrylicProductionModel
    {
       
        [Display(Name = "Production Date")]
        public DateTime AcrylicProductionDate { get; set; }
        [Display(Name = "Item")]
        public long ProductId { get; set; }
        [Display(Name = "Number Of Sheets")]
        public int NOOfSheets { get; set; }
        public string Remark { get; set; }
        public SelectList ProductList { get; set; }
        public long ProductOpStockId { get; set; }
       
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        [Display(Name = "User Name")]
        public int UserId { get; set; }
        public SelectList RackNoList { set; get; }
        public SelectList UserList { get; set; }
       
        [Display(Name = "Date From")]
        public DateTime DateFrom { set; get; }
        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }

       
        
        [Display(Name = "Rack No.")]
        public string RackNo { get; set; }
      
        [Display(Name = "Rack Number")]
        public long RackID { get; set; }
        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public bool ChkDateTo { get; set; }
        public int ChkDateIntTo { get; set; }
        

    }
}