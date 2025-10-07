using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class RecvOrderChild
    {
        public int DocQuantity { get; set; }
       // public int RecvQty { get; set; }
        public String QRCode { get; set; }
        public String GradeCode { get; set; }
        public long RecvOrderMasterId { get; set; }
        public long RecvOrderChildID { get; set; }
        public long RackID { get; set; }
        public long FitemId { get; set; }
        public virtual RecvOrderMaster RecvOrderMaster { get; set; }
    }
}
