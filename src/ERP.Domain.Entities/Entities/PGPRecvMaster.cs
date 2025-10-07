using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class PGPRecvMaster
    {
        public long PGPRecvId { get; set; }
        public long PGPRecvSerialNo { get; set; }
        public string PGPRecvNo { get; set; }
        public DateTime PGPRecvDate { get; set; }
        public long PGPMasterId { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public double TotalRecvQty { get; set; }

        public virtual ICollection<PGPRecvChild> PGPRecvChild { get; set; }
    }
}
