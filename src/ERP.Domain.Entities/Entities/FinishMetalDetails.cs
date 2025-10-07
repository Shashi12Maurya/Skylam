using System;

namespace ERP.Domain.Entities
{
    public partial class FinishMetalDetails
    {
        public int Mfid { get; set; }
        public string Mfname { get; set; }
        public string Description { get; set; }
        public DateTime? EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public string Texture { get; set; }
        public int FinishDisplayLevel { get; set; }
        public long MasterFinishId { get; set; }
    }
}
