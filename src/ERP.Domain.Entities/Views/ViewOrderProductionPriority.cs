using System;

namespace ERP.Domain.Entities
{
    public partial class ViewOrderProductionPriority
	{

		public long OrderProductionPriorityId { get; set; }
		public DateTime OrderProductionPriorityDate { get; set; }
		public long BuyerId { get; set; }
		public string BuyerName { get; set; }
		public long OrderMasterID { get; set; }
		public int Priority { get; set; }
		
		public string SessionYear { get; set; }
		public int UserID { get; set; }
		public DateTime EntryDate { get; set; }
		public string OrderNo { get; set; }

	}
}
