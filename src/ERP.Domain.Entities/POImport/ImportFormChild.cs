namespace ERP.Domain.Entities
{
    public partial class ImportFormChild
    {
        public long ImportFormChildID { get; set; }
        public long ImportFormMasterID { get; set; }
        public int SNo { get; set; }
        public long RitemID { get; set; }
        public long POChildId { get; set; }
        public string Size { get; set; }
        public string Colour { get; set; }
        public double Qty { get; set; }
        public string CostUnitSName { get; set; }
        public double Rate { get; set; }
        public double AmountIn { get; set; }
        public double AmountInRs { get; set; }
        public double Freight { get; set; }
        public double Insurance { get; set; }
        public double CustomDutyPer { get; set; }
        public double CustomDuty { get; set; }
        public double CessPer { get; set; }
        public double CessAmt { get; set; }
        public double IGSTAssesibleValue { get; set; }
        public double IGSTRate { get; set; }
        public double IGSTAmt { set; get; }
        public double ClearingDeliveryChrgs { set; get; }
        public double LandingCost { get; set; }
        public double LandingCostPerUOM { get; set; }
        public virtual ImportFormMaster ImportFormMaster { get; set; }
    }
}
