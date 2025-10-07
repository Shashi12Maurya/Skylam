
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IUnitWisePriceSetupContract
    {
        Task<string> GetAllProSubCategoryList();
        Task<List<ProductSubCategoryDetails>> GetProSubCategoryList(long subcatid);
        Task<List<FactoryUnitLocation>> GetUnitLocationList();
        Task<string> SaveUnitWisePrices(List<UnitWisePriceSetup> prices);
        Task<List<ViewUnitWisePriceSetup>> GetLatestUnitWisePrices();
        Task<string> GetSubCategoryListByCategory(long pcategoryId);
        Task<string> GetProCategoryList();
    }
}