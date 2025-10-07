using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web
{
    public partial class PackChildModel
    {
        public long PackChildId { get; set; }
        public long PackMasterId { get; set; }
        
        public double RawMaterialQty { get; set; }

        [Display(Name = "Raw Material")]
        public long RItem_ID { set; get; }

        //public string Name { get; set; }
        //public string Code { get; set; }
       
        public string RawMaterialName { get; set; }
		//public string RawMaterialCode { get; set;}
		public string Remarks { get; set; }
		public long SNo { get; set; }

	}

   
   
}
