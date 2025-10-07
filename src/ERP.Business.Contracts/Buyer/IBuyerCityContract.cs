
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IBuyerCityContract
    {
        Task<List<ViewBuyerCityDetails>> Get();
        Task<ViewBuyerCityDetails> Get(int id);
        Task<string> GetBuyerCountryList();
        Task<string> GetBuyerStateList(int Countryid);
        Task<List<ViewBuyerCityDetails>> GetBuyerCityList(string search);
        Task<int> GetNewBuyerCityId();
        Task<int> CheckDuplicate(string value);
        Task<string> Post(BuyerCityDetails value);
        Task<string> Put(BuyerCityDetails value);
        Task<int> Delete(int id);
    }
}