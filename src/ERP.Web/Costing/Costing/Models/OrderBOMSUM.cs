using System;

namespace ERP.Web.Areas.Costing.Models
{
    public partial class OrderBOMSUM
    {
        public long RowID { get; set; }
        public long RItemID { get; set; }
        public long OrderMasterID { get; set; }
        public string CategoryName { get; set; }
        public string SubCategoryName { get; set; }
        public string RMCode { get; set; }
        public string Full_Name { get; set; }
        public int BOMDisplayOrder { get; set; }
        public string OrderNo { get; set; }
        public DateTime OrderDate { get; set; }
        public double Required { get; set; }
        public int CostUnit { get; set; }
        public string CostUnitName { get; set; }
        public string CostUnitSName { get; set; }

        public int PUnit { get; set; }
        public string PUnitName { get; set; }
        public string PUnitSName { get; set; }

        public double RMQty { set; get; }
        public string RMQtyUnit { set; get; }

        public double RequiredQty { set; get; }
        public string RequiredQtyUnit { set; get; }

        public string Title { get; set; }

        public double ReserveQty { get; set; }
        public double CurrentQty { get; set; }

        public double IssueQty { set; get; }
        public double BalanceQty { set; get; }
        public double RMStock { set; get; }
        public int SNo { get; set; }
        public string PlanNo { get; set; }
        public string BuyerCode { get; set; }
        public long PlanId { get; set; }
    }
}
