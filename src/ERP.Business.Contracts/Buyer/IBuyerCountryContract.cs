
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IBuyerCountryContract
    {
        Task<List<BuyerCountryDetails>> Get();
        Task<BuyerCountryDetails> Get(int id);
        Task<List<BuyerCountryDetails>> GetBuyerCountryList(string search);
        Task<int> GetNewBuyerCountryId();
        Task<int> CheckDuplicate(string value);
        Task<string> Post(BuyerCountryDetails value);
        Task<string> Put(BuyerCountryDetails value);
        Task<int> Delete(int id);

    }
}