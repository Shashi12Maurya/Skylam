using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductRackChangeLog
    {
        public long ProductMoveAwayLogId { get; set; }
        public string QRCode { get; set; }
        public long OldRackId { get; set; }
        public string OldRackNo { get; set; }
        public long NewRackId { get; set; }
        public string NewRackNo { get; set; }
        public DateTime MoveAwayTime { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public long FitemId { get; set; }
        public string Code { get; set; }
      
       
    }
}
