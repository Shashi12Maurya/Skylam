using System;

namespace ERP.Domain.Entities
{
    public partial class POSettingsDetails
    {
        public int POSettingID { get; set; }
        public string POPrefix { get; set; }
        public string ForAnyQuery { get; set; }
        public string Declaration { get; set; }
        public string Remark { get; set; }
        public string SessionYear { get; set; }
        public int? UserId { get; set; }
        public DateTime? EntryDate { get; set; }
        public string UserName { get; set; }
        public int NeedApproval { get; set; }
        public string TermsAndConditions { get; set; }

    }
}
