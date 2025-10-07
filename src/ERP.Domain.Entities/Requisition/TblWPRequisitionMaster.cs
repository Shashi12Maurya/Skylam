using System.Collections.Generic;
using System;

namespace ERP.Domain.Entities
{
    public partial class TblWPRequisitionMaster
    {
        public long WPRequisitionMasterId { get; set; }
        public string WPRequisitionNo { get; set; }
        public DateTime WPRequisitionDate { get; set; }
        public int SerialNo { get; set; }
        public long PlanId { get; set; }
        public long BranchId { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public int CancelStatus { get; set; }
        public DateTime EntryDate { get; set; }
        public virtual ICollection<TblWPRequisitionChild> TblWPRequisitionChild { get; set; }

    }
}
