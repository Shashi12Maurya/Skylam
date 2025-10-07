using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class TblMasterCodeRM
    {
        public long MasterCodeRMId { get; set; }
        public string MasterCode { get; set; }
        public long RItem_ID { get; set; }
        public DateTime? EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int? UserId { get; set; }
    }
}
