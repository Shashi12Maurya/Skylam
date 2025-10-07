using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class DelLog_POApproval
    {
        public int LogId { get; set; }
        public long Poid { get; set; }
        public int IsApproved { get; set; }
        public long ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public DateTime ActionDate { get; set; }
    }

}
