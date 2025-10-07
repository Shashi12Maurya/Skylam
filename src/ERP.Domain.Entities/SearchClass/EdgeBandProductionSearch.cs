using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class EdgeBandProductionSearch : DataTablesSearchOptions
    {
        public long EdgeBandProductId { get; set; }
        public long NewEdgeBandProductId { get; set; }
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }
        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }
    }

    public class JsonForEdgeBandProductionList
    {
        public List<ViewFolderProductionList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
