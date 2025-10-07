
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IGatePassContract
    {

        Task<string> BuyerList();
        Task<string> GatePassTypeList();
        Task<string> GetGatePassNoList(long buyerid);
        Task<long> GetNewGatePassMasterID();
        Task<long> GetNewGatePassChildID();
        Task<TblGatePassMaster> Get_GatePass_Session(TblGatePassMaster value);
        Task<APIPostResponse> Post(TblGatePassMaster value);
        Task<long> CheckDuplicateGatePass(long id);
        Task<string> DeleteGatePass(int id);
        Task<string> GetSupplierNameList();
        Task<JsonForViewGatePassList> ViewGatePassList(GatePassSearch SO);
        Task<string> GetRMList();

    }
}