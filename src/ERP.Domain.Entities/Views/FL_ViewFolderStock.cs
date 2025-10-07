using System;

namespace ERP.Domain.Entities
{
    public partial class FL_ViewFolderStock
    {
        public long FitemId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int FolderDispatchQty { get; set; }
        public int FolderProductionQty { get; set; }
        public int FolderStock { get; set; }
    }
}
