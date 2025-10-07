using System;

namespace ERP.Domain.Entities
{
    public partial class ViewBalanaceQRForQC
    {
        public long ProductId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public long PRDId { get; set; }
        public int SourceOfQR { get; set; }
        public long ShiftId { get; set; }
        public string ShiftName { get; set; }
        public long LoadNo { get; set; }
        public long PressId { get; set; }
        public int Verify { get; set; }
        public string PressName { get; set; }
        public DateTime PlanDate { get; set; }
        public string QRCode { get; set; }
        public string BatchNo { get; set; }
        public int QRDispatchStatus { get; set; }
    }

}
