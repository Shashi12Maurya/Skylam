using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class RecvOrderMaster
    {
        public long DispatchMasterId { get; set; }
        public long RecvOrderMasterId { get; set; }
        public double TotalDocQty { get; set; }
        public double TotalRecv { get; set; }
        public double DifferIfAny { get; set; }
        public int ID { get; set; }
        public int FactoryId { get; set; }
        public DateTime EntryDate { get; set; }
        public DateTime RecvOrderDate { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public string DispatchNo { get; set; }
        public virtual ICollection<RecvOrderChild> RecvOrderChild { get; set; }
    }
}
