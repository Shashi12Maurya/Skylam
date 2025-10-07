using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IDryerContract
    {
        Task<string> GetDryerTypeList();
        Task<string> GetItemCodeList();
        Task<TblDryerPlanMaster> GetDryerPlanNo(TblDryerPlanMaster _oTblDryerPlanMaster);
        Task<List<ViewOrderForDryerPlan>> DryerPlan(DryerSearch _obj);
        Task<string> GetRCList();
        Task<APIPostResponse> Post(TblDryerPlanMaster value);
        Task<string> GetUserList();
        Task<JsonForDryerPlanMasterList> LoadDataDryerPlan(DryerSearch _obj);
        Task<string> Delete(int id);
        Task<List<ViewDryerPlanDetails>> DryerPlanDetailsList(long dryerPlanMasterId);
    }
}