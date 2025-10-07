using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class ProductBrandChangeSearch : DataTablesSearchOptions
    {
        public long ProductBrandChangeId { get; set; }
        public long FromProductId { get; set; }
        public long ToProductId { get; set; }
        public int NumberOfSheet { get; set; }
        public string ProductName { get; set; }
        public string Name { get; set; }
        public string UserName { get; set; }
        public int UserId { get; set; }

        public DateTime EntryDate { get; set; }
        public int ChkEntryDateFromInt { get; set; }
        public DateTime EntryDateFrom { set; get; }

        public int ChkEntryDateToInt { get; set; }
        public DateTime EntryDateTo { set; get; }
        public string GradeCode { get; set; }
        public string QRCode { get; set; }
    } 
   

    public class JsonForProductBrandChangeList
    {
        public List<ViewProductBrandChange> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
