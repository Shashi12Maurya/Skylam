using System;

namespace ERP.Domain.Entities
{
    public partial class ViewForPGPRecv
    {
        public long PGPMasterId { get; set; }
        public string PGPNo { get; set; }
        public DateTime PGPDate { get; set; }
        public string Code { get; set; }
        public int Comp_Id { get; set; }
        public string Comp_Name { get; set; }
        public int Comp_Qty { get; set; }
        public string Remark { get; set; }
        public long FitemId { get; set; }
        public long PGPChildId { get; set; }
        public int Qty { get; set; }
        public string SizeName { get; set; }
        public string Color { get; set; }
        public long PlanChildId { get; set; }
        public string PhotoPath { get; set; }
        public int ColorId { get; set; }
        public int SizeId { get; set; }
        public int BalQty { get; set; }
        public long PGPSerialNo { get; set; }
        public int ReturnStatus { get; set; }
    }
}
