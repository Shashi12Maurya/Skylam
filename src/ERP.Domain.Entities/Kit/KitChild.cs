using System;

namespace ERP.Domain.Entities
{
    public partial class KitChild
    {
        public long KitChildID { get; set; }
        public long KitMasterID { get; set; }
        public long FItemId { set; get; }
        public int Qty { set; get; }
        public int SNo { get; set; }
        public virtual KitMaster KitMaster { get; set; }
    }
}
