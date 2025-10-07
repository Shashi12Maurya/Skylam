using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IBuyerIfOtherThenConsigneeContract
    {
        Task<List<BuyerIfOtherThenConsigneeDetails>> Get();
        Task<BuyerIfOtherThenConsigneeDetails> Get(int id);
        Task<List<BuyerIfOtherThenConsigneeDetails>> GetBuyerIfOtherThenConsigneeList(string search);
        Task<int> CheckDuplicate(string value);
        Task<string> Post(BuyerIfOtherThenConsigneeDetails value);
        Task<string> Put(BuyerIfOtherThenConsigneeDetails value);
        Task<string> Delete(int id);

    }
}