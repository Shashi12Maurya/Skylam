using System;

namespace ERP.Domain.Entities
{
    public partial class ViewPGPRecvList
    {
        public long PGPRecvId { get; set; }
        public long PGPRecvSerialNo { get; set; }
        public string PGPRecvNo { get; set; }
        public DateTime PGPRecvDate { get; set; }
        public long PGPRecvChildId { get; set; }
        public string PGPNo { get; set; }

        public string Code { get; set; }
        public int Comp_Id { get; set; }
        public string Comp_Name { get; set; }
        // public int Comp_Qty { get; set; }
        public long FitemId { get; set; }
        public string ProductSizeName { get; set; }
        public string CLName { get; set; }
        public int ColorId { get; set; }
        public int SizeId { get; set; }
        public double Comp_RecvQty { get; set; }
        public string Remark { get; set; }
    }
}
