namespace ERP.Domain.Entities
{
    public class ViewPOForImport
    {
        public long POChildID { get; set; }
        public long POID { get; set; }
        public int SNo { get; set; }
        public int RItem_Id { get; set; }
        public double Qty { get; set; }
        public double Rate { get; set; }
        //public string Unit { get; set; }
        public string RMCode { get; set; }
        public string Full_Name { set; get; }
        public double ReceivedImportQty { set; get; }
        public string SuppUnit { set; get; }
        public string PONO { get; set; }
        public double IGSTPer { get; set; }
        public long SID { get; set; }
        public int CID { get; set; }
        public string CurrencyName { set; get; }
        public string ColorName { set; get; }
        public string SizeName { set; get; }

    }
}
