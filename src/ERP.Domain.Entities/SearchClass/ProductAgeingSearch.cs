using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class ProductAgeingSearch : DataTablesSearchOptions
    {
        public long FitemId { get; set; }
       public int DaysSinceEntry {  get; set; }


    } 
   

    public class JsonForProductAgeingList
    {
        public List<ViewProductAgeing> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
