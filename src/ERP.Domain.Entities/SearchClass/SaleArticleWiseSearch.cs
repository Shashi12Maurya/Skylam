using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class SaleArticleWiseSearch : DataTablesSearchOptions
    {
		public long BuyerId { get; set; }
		public long CategoryId { get; set; }
		public long SubCategoryId { get; set; }
		public int MonthId { get; set; }
		public int Year { get; set; }
	}

   
}
