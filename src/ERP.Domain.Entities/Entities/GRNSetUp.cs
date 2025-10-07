using System;

namespace ERP.Domain.Entities
{
    public partial class GRNSetUp
    {
        public int GRNSetUpID { get; set; }
        public string GRNPrefix { get; set; }
        public string Remark { get; set; }
        public string SessionYear { get; set; }
        public int? UserId { get; set; }
        public DateTime? EntryDate { get; set; }
        public string UserName { get; set; }
        public int NeedApproval { get; set; }
		public int ExtraReceiveAllowed { get; set; }   
		public int ExtraValue { get; set; }       


	}
}
