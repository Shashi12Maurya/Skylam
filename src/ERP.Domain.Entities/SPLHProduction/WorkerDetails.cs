using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class WorkerDetails
    {
        public int WorkerID { get; set; }
        public int WorkerProfileID { get; set; }
        public string WorkerName { get; set; }
        public string Remark { get; set; }
        public int Active { get; set; }
        public DateTime EntryDate { get; set; }
        public int UserId { get; set; }
        public long ContractorID { get; set; }
    }
}
