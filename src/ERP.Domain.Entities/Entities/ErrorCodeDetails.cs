using System;

namespace ERP.Domain.Entities
{
    public partial class ErrorCodeDetails
	{
        public long ErrorCodeId { get; set; }
        public string ErrorCode { get; set; }
        public string Description { get; set; }
        public DateTime? EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int? UserId { get; set; }
    }
}
