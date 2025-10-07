using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class TblGatePassChild
    {       
        public long GatePassChildID { get; set; }
        public long GatePassMasterID { get; set; }
        public string Description { get; set; }
        public string Remark { get; set; }
        public int MQty { get; set; }
        public long RItem_ID { set; get; }
        public virtual TblGatePassMaster TblGatePassMaster { get; set; }
    }
}
