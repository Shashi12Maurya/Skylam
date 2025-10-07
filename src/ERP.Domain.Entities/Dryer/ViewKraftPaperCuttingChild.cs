using System;

namespace ERP.Domain.Entities
{
    public partial class ViewKraftPaperCuttingChild
    {
        public long KraftPaperCuttingPlanMasterId { get; set; }
        public long KraftPaperCuttingPlanChildId { get; set; }
        public long KraftPaperId { get; set; }
        public int NoOfRole { get; set; }

        public string KraftPaperName { get; set; }
        public string KraftPaperCode { get; set; }
        public int TotalNoOfRole { get; set; }

    }
}
