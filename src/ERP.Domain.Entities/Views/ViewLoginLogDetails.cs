using System;

namespace ERP.Domain.Entities

{
    public partial class ViewLoginLogDetails
    {
        public int LoginKeyId { get; set; }
        public string UserName { get; set; }
        public DateTime LoginDate { get; set; }
        public DateTime LogOutDate { get; set; }
        public int LogOutStatus { get; set; }
        public int UserId { get; set; }
        public int UserTypeId { get; set; }
    }
}
