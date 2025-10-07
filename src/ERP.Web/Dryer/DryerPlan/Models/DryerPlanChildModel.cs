using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace ERP.Web
{
    public partial class DryerPlanChildModel
    {
        public long DryerPlanChildId { get; set; }
        [Display(Name = " Master Code")]
        public string MasterCode { get; set; }
        [Display(Name = "No.Of Sheets")]
        public double NoOfSheets { get; set; }
        public string Remarks { get; set; }
        public long DryerPlanMasterId { get; set; }
		[Display(Name = "Master Code")]
		public string Master_Code { set; get; }
		//public int SerialNo { get; set; }

		public long OrderID { get; set; }
		public long ItemID { get; set; }
        public long FItemId { get; set; }
        public long BuyerId { get; set; }
		[Display(Name = "Order No")]
		public string OrderNo {  get; set; }
		[Display(Name = "Buyer Name")]
		public string BuyerName { get; set; }
        public int RCId { get; set; }

    }

   
   
}
