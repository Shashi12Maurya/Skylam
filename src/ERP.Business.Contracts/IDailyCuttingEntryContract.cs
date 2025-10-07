using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IDailyCuttingEntryContract
    {
        Task<string> GetDryerTypeList();
        Task<string> GetItemCodeList();
        Task<string> GetShiftList();
        Task<TblDailyCuttingEntryMaster> GetCuttingEntryNo(TblDailyCuttingEntryMaster _oTblDailyCuttingEntryMaster);
        Task<APIPostResponse> Post(TblDailyCuttingEntryMaster value);
        Task<string> GetCuttingPlanNOList();
        Task<string> GetCuttingPlanNO();
        Task<long> GetNewDailyPlanChildId();
        Task<long> GetNewDailyPlanMasterId();
        Task<JsonForDailyCuttingPlanMasterList>LoadData(DryerSearch _obj);
        //Task<List<ViewDailyCuttingEntryDetails>> DailyEntryDetailsList(long dailyCuttingEntryMasterId);
        Task<List<ViewDailyCuttingPlanList>> CuttingPlanDetailsList(long dailyCuttingEntryMasterId);
        Task<string> Delete(int id);
        Task<List<ViewKraftPaperCuttingChild>> KraftPaperCuttingPlanDetails(long KraftPaperCuttingPlanMasterId);
        Task<JsonForDailyCuttingDetailsList> LoadDataDetails(DryerSearch _obj);
        Task<string> GetKraftPaperList();
        Task<int> CheckRoleBatchNo(string roleBatchNo);
            }


}