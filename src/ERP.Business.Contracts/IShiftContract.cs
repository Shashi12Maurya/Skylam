
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IShiftContract
    {
        Task<int> Delete(int id);
        Task<int> GetNewShiftId();
        Task<string> Post(ShiftDetails value);
        Task<string> Put(ShiftDetails value);
        Task<List<ShiftDetails>> Get();
        Task<ShiftDetails> Get(int id);
        Task<List<ShiftDetails>> GetShiftList(string search);
        Task<int> CheckDuplicate(string value);
    }
}