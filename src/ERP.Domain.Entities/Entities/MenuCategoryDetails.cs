namespace ERP.Domain.Entities
{
    public partial class MenuCategoryDetails
    {
        public int MenuCategoryID { get; set; }
        public string MenuCategoryName { get; set; }
        public int DisplayOrder { get; set; }
        public string BgColorCode { get; set; }
        public string TextColorCode { get; set; }

    }
}
