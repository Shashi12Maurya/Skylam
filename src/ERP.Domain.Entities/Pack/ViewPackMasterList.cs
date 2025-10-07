using System;

namespace ERP.Domain.Entities
{
    public class ViewPackMasterList
	{
        public long PackMasterId { get; set; }
		public int THID { get; set; }
		public string THName { get; set; }
        public string PackName { get; set; }
		public int MFID { get; set; }
		public string MFName { get; set; }	
		public string SessionYear { get; set; }
        public int UserID { get; set; }
        public DateTime EntryDate { get; set; }
        public int TissueOrBarrierId { get; set; }
        public string TissueOrBarrierName { get; set; }
        public long PRDPackFinishId { get; set; }
        public string PRDPackFinishName { get; set; }
    }
}
