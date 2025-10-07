using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace ERP.Web
{
    public partial class DryerDailyEntryChildModel
    {
        public long DryerDailyEnteryChildId { get; set; }
        [Display(Name = " Master Code")]
        public string MasterCode { get; set; }
        [Display(Name = "No Of Sheets")]
        public double NoOfSheets { get; set; }
        public string Remarks { get; set; }
        public long DryerDailyEnteryMasterId { get; set; }
		[Display(Name = "Master Code")]
		public string Master_Code { set; get; }
		public long OrderID { get; set; }
		public long ItemID { get; set; }
        public long FItemId { get; set; }
        public double Qty { get; set; }
        public long DryerPlanChildId { get; set; }
        public string Roll { get; set; }
        public long RackID { get; set; }
        public int RCId { get; set; }
    }
}
