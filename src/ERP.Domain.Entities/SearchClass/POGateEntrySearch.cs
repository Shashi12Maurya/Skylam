using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class POGateEntrySearch : DataTablesSearchOptions
    {
        public long POGateEntryMasterId { get; set; }
        public long POId { get; set; }
        public long SupplierId { get; set; }
        public string PONO { get; set; }
        public string POGateEntryNO { get; set; }
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }
        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }
        public long RackID { set; get; }
        public int UserID { set; get; }
        public string BatchNo { get; set; }
        public string LoadId { get; set; }
        public string GradeCode { get; set; }
        public int BrandId { get; set; }
        public int FinishId { get; set; }
    }

    public class JsonForPOGateEntryList
    {
        public List<ViewPOGateEntryMasterList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
