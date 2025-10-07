using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public partial class TblPOTracking
    {
        public long POTrackingId { get; set; }
        public long SupplierId { get; set; }
        public long POId { get; set; }
        public int POTransitTagId { get; set; }
        public string Remark { get; set; }
        public DateTime POTrackingDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
    }
}
