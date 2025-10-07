using System;

namespace ERP.Domain.Entities
{
    public partial class ShiftDetails
    {
        public int ShiftId { get; set; }
        public string ShiftName { get; set; }
        public string Remark { get; set; }
        public DateTime? EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int? UserId { get; set; }
    }
}
