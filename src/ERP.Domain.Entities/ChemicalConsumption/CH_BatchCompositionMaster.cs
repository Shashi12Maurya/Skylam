using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class CH_BatchCompositionMaster
    {
        public long CompositionMasterId { get; set; }
        public int CompositionTypeId { get; set; }
        public int PaperTypeId { get; set; }
        public double BatchCapacity { get; set; }
        public string Remarks { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
        public virtual ICollection<CH_BatchCompositionChild> CH_BatchCompositionChild { get; set; }
    }
}
