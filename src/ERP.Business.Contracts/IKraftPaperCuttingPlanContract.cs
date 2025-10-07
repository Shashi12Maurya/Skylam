using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IKraftPaperCuttingPlanContract
    {
        Task<string> GetDryerTypeList();
        Task<string> GetKraftPaperList();
        Task<string> GetShiftList();
        Task<TblKraftPaperCuttingPlanMaster> GetKraftPaperCuttingPlanNo(TblKraftPaperCuttingPlanMaster _oTblKraftPaperCuttingPlanMaster);
        Task<APIPostResponse> Post(TblKraftPaperCuttingPlanMaster value);
        Task<long> GetNewPlanMasterID();
        Task<long> GetPlanChildID();
        Task<JsonForKPPlanMasterList> LoadDataKPPlan(DryerSearch SO);
        Task<List<ViewKraftPaperCuttingPlanDetails>> KPCuttingPlanDetailsList(long kraftPaperCuttingPlanMasterId);
        Task<string> Delete(int id);
        Task<string> GetKraftPaperCuttingPlanNo();
    }
}