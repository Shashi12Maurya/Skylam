namespace ERP.Domain.Entities
{
    public partial class PGPRecvChild
    {
        public long PGPRecvChildId { get; set; }
        public long PGPRecvId { get; set; }
        public long PGPChildId { get; set; }
        public long FitemId { get; set; }
        public int SizeId { get; set; }
        public int Comp_Id { get; set; }
        public double Comp_RecvQty { get; set; }
        public int SNo { get; set; }
        public long PlanChildId { get; set; }
        public int ColorId { get; set; }
        public string Remark { get; set; }

        public virtual PGPRecvMaster PGPRecvMaster { get; set; }
    }
}
