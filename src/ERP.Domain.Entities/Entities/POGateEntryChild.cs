using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities
{
    public class POGateEntryChild
    {
        public long POGateEntryChildId { get; set; }
        public long POGateEntryMasterId { get; set; }
        public long POID { get; set; }
        public string PONO {  get; set; }

        public virtual POGateEntryMaster POGateEntryMaster { get; set; }

    }
}
