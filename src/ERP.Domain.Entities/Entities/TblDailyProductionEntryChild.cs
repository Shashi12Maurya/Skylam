using System;
namespace ERP.Domain.Entities
{
    public partial class TblDailyProductionEntryChild
    {
        public long DailyProductionEntryChildID { get; set; }
        public long DailyProductionEntryID { get; set; }
        public int ComponentID { get; set; }
        public long RitemId { get; set; }
        public int ComponentQty { get; set; }
        public double ComponentWeight { get; set; }
        public int ScrapQty { get; set; }
        public double ScrapWeight { get; set; }
        public int SNo { get; set; }
        public virtual TblDailyProductionEntryMaster TblDailyProductionEntryMaster { get; set; }
    }
}
