
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IMasterCodeRMContract
    {
        Task<string> GetItemCodeList();
        Task<List<ViewMasterCodeRMList>> GetMasterCodeList(string search);
        Task<string> GetRawMaterialList();
        Task<long> GetMasterCodeRMId();
        Task<string> Post(TblMasterCodeRM value);
        Task<string> Put(TblMasterCodeRM value);
    }
}