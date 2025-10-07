namespace ERP.Domain.Entities
{
    public partial class RMCategory
    {
        public long CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string ShortCode { get; set; }
        public string Description { get; set; }
        public int DisplayOrder { get; set; }
        public int RMGroupId { get; set; }
        public long BatchStartNo { get; set; }
        public string CatLevelTermsCondition { get; set; }
    }
}
