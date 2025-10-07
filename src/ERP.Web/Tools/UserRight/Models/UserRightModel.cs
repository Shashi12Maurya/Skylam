using System;

namespace ERP.Web.Areas.UserRight.Models
{
    public partial class UserRightModel
    {
        public long UserRightsId { get; set; }
        public int UserId { get; set; }
        public int MenuId { get; set; }
        public String MenuName { get; set; }
        public String UserName { get; set; }
        public String LoginName { get; set; }
        public bool Selected { get; set; }
        public string MenuCategoryName { get; set; }
        public int MenuCategoryID { get; set; }

    }
}
