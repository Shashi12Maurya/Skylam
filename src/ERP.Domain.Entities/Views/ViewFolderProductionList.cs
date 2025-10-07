using System;

namespace ERP.Domain.Entities
{
    public partial class ViewFolderProductionList
    {
        public long FolderProductionId { get; set; }
        public long ProductId { get; set; }
        public DateTime FolderProductionDate { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public int NOOfFolder { get; set; }
        public string Remark { get; set; }
        public string Name { get; set; }
        public string UserName { get; set; }
        public string RackNo { get; set; }
        public long RackID { get; set; }
        public int NoOfCarten { get; set; }
        public int NoOfFolderEntry { get; set; }
    }
}
