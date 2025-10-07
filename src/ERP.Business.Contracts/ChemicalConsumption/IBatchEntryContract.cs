using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IBatchEntryContract
    {
        Task<long> GetNewBatchLotNo();
        Task<string> GetCompositionList();
        Task<string> GetShiftList();
        Task<string> GetSupervisorList();
        Task<string> GetHelperList();
        Task<List<CH_ViewBatchComposition>> GetBatchCompositionDetails(int compositiontypeid);
        Task<string> GetNewBatchNo();
        Task<APIPostResponse> Post(CH_BatchMaster value);
        Task<string> GetBatchNoList();
        Task<JsonForBatchMasterList> LoadMasterData(CH_BatchEntrySearch _obj);
        Task<List<CH_ViewBatchDetails>> GetBatchDetails(int batchmasterid);
        Task<string> Delete(int id);
        Task<List<CH_DailyProductionReport>> GetDailyConsumptionReport();
        Task<string> GetPressList();
    }
}