using System;

namespace ERP.Domain.Entities
{
    public partial class AllowedIPDetails
    {
        public int AllowedIPId { get; set; }
        public string IP{ get; set; }
        public string IPProvider { get; set; }
        public string Remark { get; set; }
        public DateTime? EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int? UserId { get; set; }

    }
}
