using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace ERP.Web
{
    public partial class DailyCuttingEntryChildModel
    {
       
        public long DailyCuttingEntryChildId { get; set; }
        public double NoOfRole{ get; set; }
        public double NoOfCutting{ get; set; }
        public long DailyCuttingEntryMasterId { get; set; }
        public long KraftPaperCuttingPlanMasterId { get; set; }
        public long KraftPaperId { get; set; }
        public double Weight { get; set; }
        [Display(Name = "Role Batch No")]
        public string RoleBatchNo { get; set; }
        public int Sno { get; set; }
    }
}
