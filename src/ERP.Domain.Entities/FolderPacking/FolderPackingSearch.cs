using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class FolderPackingSearch : DataTablesSearchOptions
    {
        public long ProductId { get; set; }
        public int UserId { get; set; }
        public long CartonId { get; set; }
        public string ScanQR { get; set; }
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }
        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }  
        public long FitemId { set; get; }  
    }

    public class JsonForFolderPackingList
    {
        public List<ViewFolderCartonMaster> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
