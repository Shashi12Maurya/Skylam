using System;

namespace ERP.Domain.Entities
{
    public partial class Tbl_Requisition
    {
        public long RequisitionId { get; set; }
        public long WorkPlanId { get; set; }
        public DateTime RequisitionDate { get; set; }
        public string RequisitionNo { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
    }
}
