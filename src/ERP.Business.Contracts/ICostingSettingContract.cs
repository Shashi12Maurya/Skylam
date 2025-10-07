
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface ICostingSettingContract
    {
        Task<CostingSettingDetails> GetCostingSettingDetails();
        Task<string> Post(CostingSettingDetails value);
        Task<string> Put(CostingSettingDetails value);
        Task<List<UserDetails>> GetUserDetailsList();
    }
}