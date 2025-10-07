using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class GRNBillChild
    {
        public long GRNBillChildID { get; set; }
        public long GRNBillID { get; set; }
        public long GRNID { get; set; }
        public virtual GRNBillMaster GRNBillMaster { get; set; }
    }
}
