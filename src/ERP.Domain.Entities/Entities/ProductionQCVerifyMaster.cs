using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class ProductionQCVerifyMaster
    {
        public long QCVerifyId { get; set; }
        public long QCId { get; set; } 
        public int QCCompleteStatus { get; set; }
        public DateTime QCCompleteDate { get; set; } 
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
        public int PressId { get; set; }
        public string Remarks { get; set; }
        public DateTime QCDate { get; set; }
        public virtual ICollection<ProductionQCVerifyChild> ProductionQCVerifyChild { get; set; }
    }
}
