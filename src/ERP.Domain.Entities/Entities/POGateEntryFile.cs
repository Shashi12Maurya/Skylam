using System;

namespace ERP.Domain.Entities
{
    public partial class POGateEntryFile
    {
        public long POGateEntryFileId { get; set; }
        public long POGateEntryId { get; set; }
        public string FileLocation { get; set; }
        public string FileName { get; set; }
        public DateTime UploadDate { get; set; }
        public int UserId { get; set; }
        public string SessionYear { get; set; }
        public virtual POGateEntryMaster POGateEntryMaster { get; set; }
    }
}
