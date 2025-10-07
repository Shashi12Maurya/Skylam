
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IAllowedIPContract
    {
        Task<int> Delete(int id);
        Task<int> GetNewAllowedIPId();
        Task<string> Post(AllowedIPDetails value);
        Task<string> Put(AllowedIPDetails value);
        Task<List<UnitDetails>> Get();
        Task<AllowedIPDetails> Get(int AllowedIPId);
        Task<List<AllowedIPDetails>> GetAllowedIdList();
        Task<int> CheckDuplicate(string value);
    }
}