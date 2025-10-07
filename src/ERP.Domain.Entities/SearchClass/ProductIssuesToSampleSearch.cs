using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class ProductIssuesToSampleSearch : DataTablesSearchOptions
    {
        public long ProductIssuetToSampleId { get; set; }
        public long ProductId { get; set; }
        public string ToName { get; set; }
        public string QRCode { get; set; }
        public string Name { get; set; }
        public string UserName { get; set; }
        public int UserId { get; set; }
        public int IssueType { get; set; }
        public DateTime ProductIssuetToSampleDate { get; set; }
        public int ChkProductIssuetToSampleDateFromInt { get; set; }
        public DateTime ProductIssuetToSampleDateFrom { set; get; }

        public int ChkProductIssuetToSampleDateToInt { get; set; }
        public DateTime ProductIssuetToSampleDateTo { set; get; }
      
    } 
   

    //public class JsonForProductIssueToSampleList
    //{
    //    public List<ViewProductIssuetToSample> data { get; set; }
    //    public long recordsFiltered { get; set; }
    //    public long recordsTotal { get; set; }
    //}
    public class JsonForProductIssueToSampleList
    {
        public List<ViewDateWiseProductIssuetToSample> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }

    }
}
