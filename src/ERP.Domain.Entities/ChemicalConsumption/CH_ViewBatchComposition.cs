using System;

namespace ERP.Domain.Entities
{
    public partial class CH_ViewBatchComposition
    {
        public long CompositionChildId { get; set; }
        public long CompositionMasterId { get; set; }
        public long RItemId { get; set; }
        public double QtyOrBatch { get; set; }
        public string Name { get; set; }
        public int CompositionTypeId { get; set; }
        public int PaperTypeId { get; set; }
        public double BatchCapacity { get; set; }
        public string CompositionType { get; set; }
        public string PaperType { get; set; }
    }
}
