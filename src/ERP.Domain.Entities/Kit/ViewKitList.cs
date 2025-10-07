using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class ViewKitList
    {
        public long KitMasterID { get; set; }
        public string KitName { get; set; }
        public string Remark { get; set; }
        public string KitCode { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public long FItemId { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public DateTime EntryDate { get; set; }
        public string UserName { get; set; }
    }
}
