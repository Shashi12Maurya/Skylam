using System;

namespace ERP.Domain.Entities
{
    public class TblRMLeadTimeSetUp
    {
        public long RMLeadTimeSetupId { get; set; }

        public long? RMId { get; set; }
        public long? CategoryId { get; set; }

        public int LeadTimeDays { get; set; }
        public int BufferDays { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
    }

}
