namespace ERP.Web.Areas.StoreKeeping.Models
{
    public partial class StoreKeepingChildModel
    {
        public long StoreKeepingChildID { get; set; }
        public long StoreKeepingID { get; set; }
        public long GRNChildID { get; set; }
        public long RitemID { get; set; }
        public long RackID { get; set; }
        public double StoreKeepingQty { get; set; }
        public double Side { get; set; }
        public int SNo { get; set; }
        public long SupplierID { get; set; }
        public string LotNo { get; set; }

        public long POChildID { get; set; }
        public int PO_JobWork { get; set; }
        public double Rate { get; set; }
        public int RMCategoryId { get; set; }
        public double ForSideSerial { get; set; }
        public string PONO { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string SupplierName { get; set; }
        public double GRNQty { get; set; }
        public string CostUnit { get; set; }
        public double GRNQtySide { get; set; }
        public string GRNType { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public long StoreId { get; set; }
        public string SupplierCode { get; set; }
    }
}
