using System;

namespace ERP.Domain.Entities
{
    public partial class CostingElDelLog
    {
        public long CostingElID { get; set; }
        public long CostingID { get; set; }
        public long CostingElementID { get; set; }
        public double Percent { get; set; }
        public double ElementAmount { get; set; }
        public int SerialNo { get; set; }
        public int DelUserId { get; set; }
        public DateTime DelDateTime { get; set; }
        public virtual CostingMasterDelLog CostingMasterDelLog { get; set; }
    }
}
