using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDispatchForCarpenterApp
    {
        public string ProductShortCode { get; set; }
        public string QRCode { get; set; }
        public string DispatchNo { get; set; }
        public long DispatchMasterId { get; set; }
    }
}
