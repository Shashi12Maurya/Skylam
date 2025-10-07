using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IIssueRMForSampleContract
    {

        Task<string> GetRMList(int scatid);
        Task<string> GetSupplierList(long ritemid);
        Task<ViewRItemShow> GetRItemShow(long ritemid);
        Task<string> GetRackList();
        Task<string> Post(IssueRMForSampleMaster value);
        Task<string> Delete(int id);
        Task<string> GetRackNoList(long suppid, long rmid);
        Task<string> GetBatch_LotNoFromRM_Supp_Rack(long ritemid, long suppid, long rackid);
        Task<List<ViewIssueRMForSampleMaster>> GetIssueRMSamplePrint(long id);
        Task<List<ViewIssueRMForSampleMaster>> GetIssueRMSampleList(StoreSearch obj);
        Task<double> GetRMRackStock(long ritemid, long suppid, long rackid, string lotno);
        Task<double> GetLotRMRate(long ritemid, long suppid, string lotno);
        Task<long> GetNewIssueRMSampleID();
        //Task<int> GetIssueRMSampleSerialNo();
        Task<string> GetMonthList();
        Task<string> GetYearList();
        Task<string> GetSessionYearList();
        Task<string> GetSupplierList();
        Task<string> GetRMList();
        Task<string> GetSampleCode();
        Task<long> GetNewIssueRMSampleChildID();
        Task<string> GetIssueRMSampleNo();
        Task<List<ViewSampleRMForMaterialAnalysis>> GetIssueRMSample(long id);
        Task<List<ViewIssueRMForSampleMaster>> GetIssueRMSampleprint(long id);

        Task<long> CheckSampleCostingId(long FitemId);
        Task<string> GetSampleSizeList(long FitemId);
        Task<string> PostIssueRMForSampleReturn(IssueRMForSampleReturn value);
        Task<List<ViewIssueRMForSampleReturn>> GetIssueRMSampleReturnList(StoreSearch obj);
        Task<JsonForIssueRMForSample> LoadDataIssueRMForSample(StoreSearch _obj);
        Task<JsonForIssueRMForSampleReturn> LoadDataIssueRMSampleReturn(StoreSearch _obj);
        Task<List<ViewRMStockRackWise>> GetViewRawMateriaStockRackWise(long ritemid);
        Task<string> GetUserBranchList();

    }
}