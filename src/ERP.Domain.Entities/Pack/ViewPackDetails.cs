using System;

namespace ERP.Domain.Entities
{
    public class ViewPackDetails
	{
        public long PackMasterId { get; set; }
		public long PackChildId { get; set; }
		public long RitemId { get; set; }
		public string RawMaterialName { get; set; }
		public string RawMaterialCode { get; set; }
		public double RawMaterialQty { get; set; }
		public string PackName { get; set; }
		public int THID { get; set; }
		public string THName { get; set; }		
		public int MFID { get; set; }
		public string MFName { get; set; }
		public int UserID { get; set; }
		public string SessionYear { get; set; }
        public DateTime EntryDate { get; set; }
		public string Remarks { get; set; }
		public long SNo { get; set; }
		public int TissueOrBarrierId { get; set; }
		public string TissueOrBarrierName { get; set; }
        public long PRDPackFinishId { get; set; }
        public string PRDPackFinishName { get; set; }

    }
}
