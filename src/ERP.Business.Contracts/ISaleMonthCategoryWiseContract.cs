
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface ISaleMonthCategoryWiseContract
    {
        Task<JsonForSaleMonthWiseList> LoadData(SaleMonthWiseSearch _obj);
        Task<string> GetProCategoryList();
        Task<string> GetMonthList();
        Task<string> GetYearList();
		Task<string> GetProSubCategoryList(long pcategoryId);
		Task<List<ViewSaleMonthCategoryWise>> GetSaleMonthCategoryWiseList(SaleMonthWiseSearch so);
		Task<List<ViewSaleMonthCategoryWise>> GetSaleMonthList(SaleMonthWiseSearch sm);
	}
}