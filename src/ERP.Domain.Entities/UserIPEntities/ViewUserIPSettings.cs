using System;

namespace ERP.Domain.Entities
{
    public partial class ViewUserIPSettings
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string LoginName { get; set; }
        public int UserTypeId { get; set; }
        public string UserTypeName { get; set; }
        public int IsActive { get; set; }
        public int TblUserIPSettingsId { get; set; }
        public int RequireIPValidation { get; set; }
    }
}
