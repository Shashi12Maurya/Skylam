using System.Collections.Generic;
using System;

namespace ERP.Domain.Entities
{
    public partial class TblWPRequisitionChild
    {
        public long WPRequisitionChildId { get; set; }
        public long WPRequisitionMasterId { get; set; }
        public long RitemId { get; set; }
        public double RequisitionQty { get; set; }
        public int SNo { get; set; }
        public virtual TblWPRequisitionMaster TblWPRequisitionMaster { get; set; }

    }
}
