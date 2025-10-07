
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IBuyerStateContract
    {
        Task<List<ViewBuyerStateDetails>> Get();
        Task<BuyerStateDetails> Get(int id);
        Task<string> GetBuyerCountryList();
        Task<List<ViewBuyerStateDetails>> GetBuyerStateList(string search);
        Task<int> GetNewBuyerStateId();
        Task<int> CheckDuplicate(string value);
        Task<string> Post(BuyerStateDetails value);
        Task<string> Put(BuyerStateDetails value);
        Task<int> Delete(int id);

    }
}