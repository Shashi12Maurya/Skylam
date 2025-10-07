using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.POGateEntry.Models
{
    public  class POGateEntryModel
    {
        public long POGateEntryMasterId { set; get; }
        public string SessionYear { get; set; }
        [Display(Name = "Gate Entry Date")]
        public DateTime POGateEntryDate { get; set; }
        [Display(Name = "Gate Entry No.")]
        public string POGateEntryNO { get; set; }
        [Display(Name = "Entry Date Time")]
        public DateTime EntryDateTime { get; set; }
        [Display(Name = "Supplier")]
        public long SupplierId { get; set; }
        [Display(Name = "Driver Name")]
        public string DriverName { get; set; }
        [Display(Name = "Vechile No")]
        public string VechileNO { get; set; }
        [Display(Name = "Mobile No")]
        public string MobileNo { get; set; }
      
        public string Remark { get; set; }
        [Display(Name = "Scan PO")]
        public long POIDS { get; set; }
        public string PONOS { get; set; }
        public bool ChkPoGateEntryDateFrom { get; set; }
        public int ChkPoGateEntryDateFromInt { get; set; }

        //Search Date To
        public bool ChkPoGateEntryDateTo { get; set; }
        public int ChkPoGateEntryDateToInt { get; set; }
        [Display(Name = "Date To")]
        public DateTime PoGateEntryDateTo { set; get; }
        public int EditMode { set; get; }
        [Display(Name = "Scan PO")]
        public long POID {  get; set; }
        public string PONO { get; set; }
        public long SID { get; set; }
        public int SerialNo {  get; set; }
        public string SupplierName { get; set; }
        [Display(Name = "Photo")]
        public string PhotoPath { set; get; }
        public List<POGateEntryChildModel> POGateEntryChildModel { get; set; }
        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public bool ChkDateTo { get; set; }
        public int ChkDateIntTo { get; set; }
        [Display(Name = "Date From")]
        public DateTime DateFrom { set; get; }
        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }
        public SelectList SupplierList { set; get; }
    }
}