using System;

namespace ERP.Domain.Entities
{
    public partial class ViewFolderCartonMaster
    {
        public long CartonId { get; set; }
        public string CartonNo { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
        public int NoOfFolder { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public long ProductId { get; set; }
    }
}
