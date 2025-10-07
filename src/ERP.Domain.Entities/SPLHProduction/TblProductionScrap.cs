using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class TblProductionScrap
    {
        public long ProductionScrapId { get; set; }
        public DateTime ProductionScrapDate { get; set; }
        public long ShiftId { get; set; }
        public double Weight { set; get; }
        public long RItem_ID { set; get; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public string Remark { get; set; }
        public int UserId { get; set; }
        public long PressMasterId { set; get; }
    }


}
