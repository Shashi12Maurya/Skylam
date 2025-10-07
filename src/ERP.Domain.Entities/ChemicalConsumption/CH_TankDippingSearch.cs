using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class CH_TankDippingSearch : DataTablesSearchOptions
    {
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }
        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }
        public int CompositionTypeId { get; set; }
    }

    public class JsonForTankDippingList
    {
        public List<CH_ViewTankDipping> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
