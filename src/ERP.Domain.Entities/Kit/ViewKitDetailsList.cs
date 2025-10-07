using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class ViewKitDetailsList
    {
        public long KitChildID { get; set; }
        public long KitMasterID { get; set; }
        public long FItemId { set; get; }
        public long ProductId { set; get; }
        public int Qty { set; get; }
        public int SNo { get; set; }
        //public string KitName { get; set; }
        public string Remark { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public DateTime EntryDate { get; set; }

    }
}
