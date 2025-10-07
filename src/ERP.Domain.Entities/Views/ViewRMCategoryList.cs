namespace ERP.Domain.Entities
{
    public class ViewRMCategoryList
    {
        public long CategoryID { get; set; }
        public int RMGroupId { get; set; }
        public string RMGroupName { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public int DisplayOrder { get; set; }
        public string ShortCode { get; set; }
        public long BatchStartNo { get; set; }
        public string CatLevelTermsCondition { get; set; }


    }

}
