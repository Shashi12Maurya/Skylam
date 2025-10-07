using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace ERP.Web
{
    public partial class KraftPaperCuttingPlanChildModel
    {
        public long KraftPaperCuttingPlanChildId { get; set; }
        public long KraftPaperCuttingPlanMasterId { get; set; }
        public long KraftPaperId { get; set; }
        public int NoOfRole { get; set; }
        public int SNo { get; set; }


    }



}
