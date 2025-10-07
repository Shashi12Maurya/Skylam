using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP.Web.Areas.GatePass.Models
{
    public class GatePassModel
    {
        [Display(Name = "Gate Pass No")]
        public long GatePassMasterID { get; set; }
        public long GatePassChildID { get; set; }
        public int GatePassSerial { get; set; }
        [Display(Name = "Gate Pass No")]
        public string GatePassNo { get; set; }
      
        public SelectList GatePassList { get; set; }
        [Display(Name = "Location")]
        public string VehicleNo { get; set; }
        [Display(Name = "Gate Pass Date")]
        public DateTime GatePassDate { get; set; }
        [Display(Name = "Gate Pass Time")]
        //public DateTime GatePassTime { get; set; }
        [DataType(DataType.Time)]
        [DisplayFormat(DataFormatString = "{0:hh\\:mm}", ApplyFormatInEditMode = true)]
        public TimeSpan GatePassTime { get; set; }
        [Display(Name = "Work By")]
        public string Name { get; set; }
        [Display(Name = "Checked By")]
        public string CheckedBy { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public DateTime EntryDate { get; set; }
        [Display(Name = "Gate Pass Type")]
        public int GatePassType { get; set; }
        public int EditMode { get; set; }
        public SelectList GatePassTypeList { get; set; }
        public  List<GatePassChildModel> GatePassChildModel { get; set; }
        [Display(Name ="GatePass Dt From")]
        public DateTime GatePassDateFrom { get; set; }
        [Display(Name = "GatePass Dt To")]
        public DateTime GatePassDateTo { get; set; }
   
        public bool ChkGatePassDateFromInt { get; set; }
        public bool ChkGatePassdateto { get; set; }

        public bool Manual { get; set; }
        [Display(Name = "(To) Name")]
        public string ToName { get; set; }
        public string Description { get; set; }
        public string Remark { get; set; }
        [Display(Name = "Qty")]
        public int MQty { get; set; }
        public int IsManualEntry { get; set; }
        public string Comment { get; set; }
        public string FileUpload { get; set; }
        [Display(Name = "Supplier")]
        public long SupplierId { get; set; }
        public SelectList SupplierList { set; get; }
        [Display(Name = "Raw Material")]
        public long RItem_ID { set; get; }
        public SelectList RMList { set; get; }
    }

}