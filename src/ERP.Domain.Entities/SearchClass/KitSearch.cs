using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace ERP.Domain.Entities
{
    public class KitSearch : DataTablesSearchOptions
    {

        public long FItemId { get; set; }
        public string KitName { get; set; }
        public string KitCode { get; set; }
        public bool ChkKitdatefrom { get; set; }
        public int ChkKitDateFromInt { get; set; }
        public bool ChkKitdateto { get; set; }
        public int ChkKitDateToInt { get; set; }
        public DateTime KitdateFrom { set; get; }
        public DateTime KitDateTo { set; get; }
        public long KitMasterID { get; set; }

    }
    
    public class JsonForKit
    {
        public List<ViewKitList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForDailyKitPRD
    {
        public List<ViewDailyKitPRDList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}

