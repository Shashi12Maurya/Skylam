namespace ERP.Web.Areas.Costing.Models
{
    public partial class CostingRMModel
    {
        public long CostingRMID { get; set; }
        public long CostingID { get; set; }
        public long RItemID { get; set; }
        public double RMQty { get; set; }
        public double CWAS { get; set; }
        public double CAfterWAS { get; set; }
        public string CAfterWASUnit { get; set; }
        public double RMPrice { get; set; }
        public double CurrentPrice { get; set; }

        public double RMCAmount { get; set; }
        public double BOMWAS { get; set; }
        public double BOMAfterWas { get; set; }
        public double RMBAmount { get; set; }
        public int SerialNo { get; set; }
        public string Unit { get; set; }
        public string RMCode { set; get; }
        public string RMSubCategory { set; get; }
        public string Full_Name { set; get; }
        public string Name { set; get; }
        public string Title { set; get; }
        public string CostUnitSName { get; set; }
        public string RMCategory { get; set; }

        public int IsComponent { get; set; }
        public string Component { get; set; }
        public bool ChkIsComponent { get; set; }
        public long SupplierId { get; set; }

        public int IsSizeRM { get; set; }
        public long CostingSizeRMId { get; set; }

        public int TaxId { get; set; }
        public double TaxPer { get; set; }
        public string TaxFullName { get; set; }
        public double TaxAmount { get; set; }
        //  public double TaxAmount { get; set; }
    }
}
