using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{

    public class GatePassSearch : DataTablesSearchOptions
    {

        public long SupplierId { get; set; }
        public string VehicleNo { get; set; }
        public string GatePassNo { get; set; }
        public int GatePassType { get; set; }

        public int ChkGatePassDateFromInt { get; set; }
        public int ChkGatePassDateToInt { get; set; }
        public DateTime GatePassDateFrom { set; get; }
        public DateTime GatePassDateTo { set; get; }
    }
    public class JsonForViewGatePassList
    {
        public List<ViewGatePassList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
