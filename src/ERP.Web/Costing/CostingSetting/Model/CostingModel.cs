using ERP.Web.Areas.UserRight.Models;
using System.Collections.Generic;

namespace ERP.Web.Areas.CostingSetting.Models
{
    public class CostingSettingModel
    {
        public long CostingSettingId { get; set; }
        public int SensitiveInformationStatus { get; set; }
        public int ReportType { get; set; }
        public bool SISChk { get; set; }
        public List<UserRightModel> UserRightModel { get; set; }
    }
}
