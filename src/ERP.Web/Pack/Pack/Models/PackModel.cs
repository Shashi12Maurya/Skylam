using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP.Web
{
    public partial class PackModel
    {
        public long PackMasterId { set; get; }
		[Display(Name = "Pack Name")]
		public string PackName { get; set; }
        [Display(Name = "Thickness")]
        public int THID { get; set; }
        [Display(Name = "Finish")]
		public int FinishId { set; get; }

		public string SessionYear { get; set; }
		
		public int UserID { get; set; }
       
        public DateTime EntryDate { set; get; }
       
		public List<PackChildModel> PackChildModel { get; set; }

        public SelectList RawMaterialList { set; get; }
        public SelectList FinishsList { set; get; }
        public SelectList ThicknessList { set; get; }

        public double RawMaterialQty { get; set; }
        public int EditMode { set; get; }
		

		[Display(Name = "Raw Material")]
        public long RItem_ID { set; get; }
        //[Display(Name = "RM Name")]
        //public string RawMaterialName { get; set; }
        //[Display(Name = "RM Code")]
        //public string RawMaterialCode { get; set; }
        
        //public string PUnitSName { get; set; }  
        public long FromFitemId { get; set; }
        public long FromBrixId { get; set; }
        public string Remarks { get; set; }
        public long SNo { get; set; }
        [Display(Name = "Tissue/Barrier")]
        public int TissueOrBarrierId { get; set; }
        public String TissueOrBarrierName { get; set; }
        public SelectList TissueOrBarrierList { get; set; }

        [Display(Name = "PRD Finish")]
        public long PRDPackFinishId { get; set; }
        

    }
}