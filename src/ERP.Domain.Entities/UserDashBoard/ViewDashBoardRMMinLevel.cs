namespace ERP.Domain.Entities
{
    public class ViewDashBoardRMMinLevel
    {
        public long RItem_Id { get; set; }
        public string Code { get; set; }
        public string Full_Name { get; set; }
        public double CurrentStock { get; set; }
        public double Min_Stock { get; set; }
        public double ShortQty { get; set; }
        public string CostUnitSName { get; set; }
    }
}
