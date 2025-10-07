namespace ERP.Web.Areas.Costing.Models
{
    public partial class CostingElModel
    {
        public long CostingElID { get; set; }
        public long CostingID { get; set; }
        public long CostingElementID { get; set; }
        public double Percent { get; set; }
        public double ElementAmount { get; set; }
        public int SerialNo { get; set; }

        public string CostingElementName { get; set; }
    }
}
