namespace ERP.Domain.Entities
{
    public partial class PGPChild
    {
        public long PGPChildId { get; set; }
        public long PGPMasterId { get; set; }
        public long FitemId { get; set; }
        public string Code { get; set; }
        public int Comp_Id { get; set; }
        public int Comp_Qty { get; set; }
        public int Qty { get; set; }
        public int SNo { get; set; }
        public string Remark { get; set; }
        public int SizeId { get; set; }
        public string SizeName { get; set; }
        public int ColorId { get; set; }
        public string Color { get; set; }
        public long PlanChildId { get; set; }
        public virtual PGPMaster PGPMaster { get; set; }
    }
}
