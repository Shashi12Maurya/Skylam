
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IBuyerWisePriceSetupContract
    {
        Task<string> GetUnitLocationList();
        Task<string> GetBuyerList();
        //Task<List<ViewUnitWisePriceSetup>> GetLatestUnitWisePrices(int UnitId);
        Task<List<ViewUnitWiseWithBuyerWisePrices>> GetLatestUnitWisePrices(int UnitId, long BuyerId);
        Task<string> SaveBuyerWisePrices(List<BuyerWisePriceSetup> prices);
        Task<List<ProductSubCategoryDetails>> GetProSubCategoryList();
        //Task<List<ProductSubCategoryDetails>> GetProSubCategoryList(long subcatid);
        //Task<string> SaveUnitWisePrices(List<UnitWisePriceSetup> prices);

    }
}