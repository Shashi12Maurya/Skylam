using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP.Web.Areas.RMCat.Models
{
    public class RMCategoryModel
    {
        public long CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string ShortCode { get; set; }
        public string Description { get; set; }
        public int DisplayOrder { get; set; }
        public int RMGroupId { get; set; }
        public SelectList RMGroupList { set; get; }
        public long BatchStartNo { get; set; }
        public string CatLevelTermsCondition { get; set; }
    }
}