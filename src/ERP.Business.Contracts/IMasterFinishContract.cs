
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IMasterFinishContract
    {
        Task<int> Delete(int id);
        Task<int> GetNewMasterFinishId();
        Task<string> Post(TblMasterFinish value);
        Task<string> Put(TblMasterFinish value);
        Task<List<TblMasterFinish>> Get();
        Task<TblMasterFinish> Get(int id);
        Task<List<TblMasterFinish>> GetMasterFinishList(string search);
        Task<int> CheckDuplicate(string value);
    }
}