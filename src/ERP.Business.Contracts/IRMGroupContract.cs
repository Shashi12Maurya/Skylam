
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IRMGroupContract
    {
        Task<List<RMGroupDetails>> Get();
        Task<RMGroupDetails> Get(int id);
        Task<List<RMGroupDetails>> GetRMGroupList(string search);
        Task<int> GetNewRMGroupId();
        Task<int> CheckDuplicate(string value);
        Task<string> Post(RMGroupDetails value);
        Task<string> Put(RMGroupDetails value);
        Task<int> Delete(int id);

    }
}