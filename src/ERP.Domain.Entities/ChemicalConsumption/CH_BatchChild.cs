using System;

namespace ERP.Domain.Entities
{
    public partial class CH_BatchChild
    {
        public long BatchChildId { get; set; }
        public long BatchMasterId { get; set; }
        public long RItemId { get; set; }
        public double Qty { get; set; }
        public virtual CH_BatchMaster CH_BatchMaster { get; set; }
    }
}
