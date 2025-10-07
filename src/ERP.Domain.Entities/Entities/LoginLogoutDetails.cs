using System;

namespace ERP.Domain.Entities
{
    public partial class LoginLogDetails
    {
        public int UserId { get; set; }
        public int LoginKeyId { get; set; }
        public DateTime LoginDate { get; set; }
        public DateTime LogOutDate { get; set; }
        public int LogOutStatus { get; set; }
    }
}
