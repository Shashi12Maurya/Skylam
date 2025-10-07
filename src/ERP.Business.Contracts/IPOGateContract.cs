using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IPOGateContract
    {
        Task<APIPostResponse> Post(POGateEntryMaster value);
        Task<APIPostResponse> Put(POGateEntryMaster value);
        Task<long> GetNewPoGateEntryMasterID();
        Task<long> GetPoGateEntryChildID();
        Task<List<POGateEntryMaster>> Get();
        Task<POGateEntryMaster> Get(int id);
        Task<ViewPOMasterList> GetPOGateid(long id);
        Task<JsonForPOGateEntryList> LoadData(POGateEntrySearch _osearch);
        Task<string> GetSupplierList();
        Task<POGateEntryMaster> GetPOGateEntryNo_Session(POGateEntryMaster _oPOGateEntryMaster);
        Task<long> GetNewPoGateEntryFileId();
        Task<List<POGateEntryFile>> GetPOGateEntryFilesList(long pogateentryid);
        Task<string> Delete(int id);

    }
}