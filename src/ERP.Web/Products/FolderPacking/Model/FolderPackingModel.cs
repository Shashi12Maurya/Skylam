using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.FolderPacking.Models
{
    public class FolderPackingModel
    {
        [Display(Name = "Carton No.")]
        public long CartonId { get; set; }
        public SelectList CartonNoList { set; get; }
        public string CartonNo { get; set; }
        public List<string> QRList { get; set; }
        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public bool ChkDateTo { get; set; }
        public int ChkDateIntTo { get; set; }
        [Display(Name = "Date From")]
        public DateTime DateFrom { set; get; }
        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }
        [Display(Name = "User Name")]
        public int UserId { get; set; }
        public SelectList UserList { get; set; }
        [Display(Name = "Product")]
        public long FItemId { set; get; }
        public SelectList ProductCodeList { get; set; }
    }
}
