using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class GatePassTypeDetails
    {
        public int GatePassTypeId { get; set; }
        public string GatePassTypeName { get; set; }
        public DateTime? EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int? UserID { get; set; }
    }
}
