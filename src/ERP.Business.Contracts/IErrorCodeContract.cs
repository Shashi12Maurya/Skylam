
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IErrorCodeContract
    {
        Task<int> Delete(int id);
        Task<long> GetNewErrorCodeId();
        Task<string> Post(ErrorCodeDetails value);
        Task<string> Put(ErrorCodeDetails value);
        Task<List<ErrorCodeDetails>> Get();
        Task<ErrorCodeDetails> Get(int id);
        Task<List<ErrorCodeDetails>> GetErrorCodeList(string search);
        Task<int> CheckDuplicate(string value);
    }
}