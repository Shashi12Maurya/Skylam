using System;

namespace ERP.Domain.Entities
{
    public partial class TblKraftPaperCuttingPlanChild
    {
        public long KraftPaperCuttingPlanChildId { get; set; }
        public long KraftPaperCuttingPlanMasterId { get; set; }
        public virtual TblKraftPaperCuttingPlanMaster TblKraftPaperCuttingPlanMaster { get; set; }



        public long KraftPaperId { get; set; }
        public int NoOfRole { get; set; }
        public int SNo { get; set; }


    }
}
