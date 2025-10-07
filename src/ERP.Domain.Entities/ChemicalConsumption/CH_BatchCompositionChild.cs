using System;

namespace ERP.Domain.Entities
{
    public partial class CH_BatchCompositionChild
    {
        public long CompositionChildId { get; set; }
        public long CompositionMasterId { get; set; }
        public long RItemId { get; set; }
        public double QtyOrBatch { get; set; }
        public virtual CH_BatchCompositionMaster CH_BatchCompositionMaster { get; set; }
    }
}
