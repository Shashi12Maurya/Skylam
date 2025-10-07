using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class CH_BatchEntrySearch : DataTablesSearchOptions
    {
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }
        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }
        public long BatchMasterId { get; set; }
        public int ShiftId { get; set; }
        public int CompositionTypeId { get; set; }
        public int SupervisorId { get; set; }
        public int HelperId { get; set; }
        public long BatchLotNo { get; set; }
        public long PressId { get; set; }
    }

    public class JsonForBatchMasterList
    {
        public List<CH_ViewBatchMasterList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
