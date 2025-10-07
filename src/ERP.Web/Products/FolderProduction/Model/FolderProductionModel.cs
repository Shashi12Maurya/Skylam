using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.FolderProduction.Models
{
    public class FolderProductionModel
    {
       
        [Display(Name = "Production Date")]
        public DateTime FolderProductionDate { get; set; }
        [Display(Name = "Folder Name")]
        public long ProductId { get; set; }
        [Display(Name = "Number Of Folder")]
        public int NOOfFolder { get; set; }
        public string Remark { get; set; }
        public SelectList ProductList { get; set; }
        public long ProductOpStockId { get; set; }
       
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        [Display(Name = "User Name")]
        public int UserId { get; set; }
        public SelectList RackNoList { set; get; }
        public SelectList UserList { get; set; }
        public SelectList BrandList { get; set; }
        

        [Display(Name = "Category")]
        public long CategoryId { get; set; }
        public SelectList CategoryList { get; set; }
        [Display(Name = "Sub Category")]
        public long SubCategoryId { get; set; }
        public SelectList SubCategoryList { get; set; }

        [Display(Name = "Product Status")]
        public long ProductStatusId { get; set; }
        public SelectList ProductStatusList { get; set; }
       
        [Display(Name = "Date From")]
        public DateTime DateFrom { set; get; }
        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }

       
        
        [Display(Name = "Rack No.")]
        public string RackNo { get; set; }
        [Display(Name = "Brand")]
        public long BrandId { get; set; }
        [Display(Name = "Batch No")]
        public string BatchNo { get; set; }
        [Display(Name = "Vch No(From QC)")]
        public string LoadId { get; set; }

        [Display(Name = "Rack Number")]
        public long RackID { get; set; }
        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public bool ChkDateTo { get; set; }
        public int ChkDateIntTo { get; set; }
        public List<ViewProductOpStockDetails> ViewProductOpStockDetails { get; set; }
        [Display(Name = "No Of Folder In Box")]
        public int NoOfFolderEntry { get; set; }
        [Display(Name = "Number Of Box ")]
        public int NoOfCarten { get; set; }
        [Display(Name = "Product")]
        public long FItemId { set; get; }
        public SelectList ProductCodeList { get; set; }

    }
}