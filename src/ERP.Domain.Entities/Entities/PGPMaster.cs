using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class PGPMaster
    {
        public long PGPMasterId { get; set; }
        public long PGPSerialNo { get; set; }
        public string PGPNO { get; set; }
        public long ContractorID { get; set; }
        public DateTime PGPDate { get; set; }
        public long ToBranchId { get; set; }
        public long FromBranchId { get; set; }
        public int ProcessID { get; set; }
        public long PlanId { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public string Remark { get; set; }
        public double TotalProdQty { get; set; }
        public double TotalCompQty { get; set; }
        public DateTime EstimatedRecieveDate { get; set; }
        public int ReturnStatus { get; set; }
        public virtual ICollection<PGPChild> PGPChild { get; set; }
    }
}
