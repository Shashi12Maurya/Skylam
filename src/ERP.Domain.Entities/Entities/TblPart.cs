using System;

namespace ERP.Domain.Entities
{
    public partial class TblPart
    {
        public long PartID { get; set; }
        public int CompId { get; set; }
        public long FitemId { get; set; }
        public string DWGNo { get; set; }
        public string PartCode { get; set; }
        public string MAT { get; set; }
        public double Weight { get; set; }
        public string Recovery { get; set; }
        public string SheetThikness { get; set; }
        public string SurfaceTreatment { get; set; }
        public int Qty { get; set; }
        public string Remark { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public long RitemId { get; set; }
        public int ComponentTypeID { get; set; }
    }
}
