using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IDryerDailyEntryContract
    {
        Task<string> GetDryerPlanNOList();
        Task<string> GetItemCodeList();
        Task<string> GetShiftList();
        Task<TblDryerDailyEntryMaster> GetDryerEntryNo_Session(TblDryerDailyEntryMaster _oTblDryerDailyEntryMaster);
        Task<string> GetRackList();
        Task<List<ViewDryerPlanForDryerEntryChild>> DryerPlanDetails(long dryerPlanMasterId);
        Task<APIPostResponse> Post(TblDryerDailyEntryMaster value);
        Task<JsonForDryerDailyList> LoadData(DryerDailySearch _osearch);
        Task<List<ViewDryerDailyEntryDetails>> DryerEntryDetailsList(long dryerDailyEnteryMasterId);
        Task<string> Delete(int id);
        Task<JsonForAcRoomsStock> LoadDataAcRoomStockList(DryerDailySearch _osearch);
        Task<string> GetDryerTypeList();
        Task<JsonForMasterCode> LoadDataMasterCode(DryerDailySearch _osearch);

    }
}