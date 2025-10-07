using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class ViewSPLH_PRDPlanDetailsList
    {
        public long PRDPlanChildID { get; set; }
        public long PRDPlanMasterID { get; set; }
        public long PressMasterId { get; set; }
        public string PlanNo { get; set; }
        public string PressName { get; set; }
        public DateTime PlanDate { get; set; }
        public long FItemId { set; get; }
        public int NoofRole { set; get; }
        public int NoofQR { set; get; }
        public string Name { get; set; }
        public string RawMaterialCode { get; set; }      
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public DateTime EntryDate { get; set; }
        public int SNo { get; set; }
        public long RItem_ID { set; get; }
        public string Remark { get; set; }
        public string PlanName { get; set; }
        public string UserName { get; set; }
        public int ApprovedBy { get; set; }
        public int ApproveStatus { get; set; }
        public DateTime ApproveDate { get; set; }
        public string ApprovedByName { get; set; }

    }
}
