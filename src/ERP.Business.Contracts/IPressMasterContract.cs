
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IPressMasterContract
    {
        Task<int> Delete(int id);
        Task<long> GetNewPressMasterId();
        Task<string> Post(TblPressMaster value);
        Task<string> Put(TblPressMaster value);
        Task<List<TblPressMaster>> Get();
        Task<TblPressMaster> Get(int id);
        Task<List<TblPressMaster>> GetPressMasterList(string search);
        Task<int> CheckDuplicate(string value);
    }
}