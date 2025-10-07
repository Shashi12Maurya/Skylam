using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductMovement
	{
		
		public DateTime DispatchCompleteDate { get; set; }
		public string ItemCode { get; set; }
		public long FitemId { get; set; }
		public int Quantity { get; set; }
		public string Code { get; set; }
		public string ProductCategoryName { get; set; }
		public string ProductSubCategoryName { get; set; }
		public long MasterBelongTo { get; set; }
		public long BelongTo { get; set; }
	}
}
