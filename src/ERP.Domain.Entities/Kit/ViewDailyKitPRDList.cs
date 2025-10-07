using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class ViewDailyKitPRDList
    {
        public long DailyKitPRDMasterID { get; set; }
        public long KitMasterID { get; set; }
        public long NoOfKit { get; set; }
        public long FitemId { get; set; }
        public DateTime DailyKitPRDDate { get; set; }
        public string KitName { get; set; }
        public string KitCode { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }

        public string UserName { get; set; }
        public DateTime EntryDate { get; set; }
    }
}
