using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class ViewDailyKitPRDDetails
    {
        public long DailyKitPRDMasterID { get; set; }
        public long KitMasterID { get; set; }
        public long NoOfKit { get; set; }
        public DateTime DailyKitPRDDate { get; set; }
        public string KitName { get; set; }
        public string KitCode { get; set; }
        public long DailyKitPRDChildID { get; set; }
        public long FItemId { set; get; }
        public int Qty { set; get; }
        public int UseQty { set; get; }
        public int SNo { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }

    }
}
