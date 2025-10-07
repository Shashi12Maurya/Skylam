using System;

namespace ERP.Domain.Entities
{
    public partial class TblPressMaster
    {
        public long PressMasterId { get; set; }
        public string PressName { get; set; }
        public DateTime? EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int? UserId { get; set; }
    }
}
