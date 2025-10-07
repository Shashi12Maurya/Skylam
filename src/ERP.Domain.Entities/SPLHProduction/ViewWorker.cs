using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class ViewWorker
    {
        public string WorkerProfileName { get; set; }
        public int WorkerID { get; set; }
        public string WorkerName { get; set; }
        public int WorkerProfileID { get; set; }
        public string Remark { get; set; }
        public int Active { get; set; }
        public long ContractorID { get; set; }
    }
}
