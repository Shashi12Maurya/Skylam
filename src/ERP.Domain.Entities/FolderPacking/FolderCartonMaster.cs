using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class FolderCartonMaster
    {
        public long CartonId { get; set; }
        public string CartonNo { get; set; }
        public long CartonSNo { get; set; }
        public int UserId { get; set; }
        public string SessionYear { get; set; }
        public DateTime EntryDate { get; set; }
        public ICollection<FolderCartonChild> FolderCartonChild { get; set; }
    }

}
