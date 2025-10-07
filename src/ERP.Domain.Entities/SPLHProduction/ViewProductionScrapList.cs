using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class ViewProductionScrapList
    {
        public long ProductionScrapId { get; set; }
        public DateTime ProductionScrapDate { get; set; }
        public long ShiftId { get; set; }
        public double Weight { set; get; }
        public long RItem_ID { set; get; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public string ShiftName { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string UserName { get; set; }
        public string Remark { get; set; }
        public int UserId { get; set; }
        public long PressMasterId { set; get; }
        public string PressName { get; set; }

    }
}
