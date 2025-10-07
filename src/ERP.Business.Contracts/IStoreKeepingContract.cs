using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IStoreKeepingContract
    {
        Task<List<StoreKeepingMaster>> Get();
        Task<StoreKeepingMaster> Get(long Grnid);

        //Task<List<ViewGRNMaster>> GetViewGRNMaster(string search);  
        //Task<List<ViewGRNMaster>> GetViewGRNMasterForCancelList();  
        //Task<List<ViewGRNChild>> GetGRNChild(long Grnid);

        Task<long> GetNewStoreKeepingID();
        Task<long> GetNewStoreKeepingChildID();

        Task<long> GetNewStoreKeepingSerial();
        Task<string> GetNewStoreKeepingNO();

        Task<string> GetStoreList();
        Task<string> GetGRNList();
        Task<string> GetRackNoList(long suppid, long rmid);
        Task<string> GetStoreRackList(long storeid);

        Task<List<ViewGRNForStoreKeeping>> GetViewGRNForStoreKeeping(long grnid);
        Task<ViewGRNMaster> GetViewGRNMaster(long grnid);

        Task<APIPostResponse> Post(StoreKeepingMaster value);
        Task<APIPostResponse> Put(StoreKeepingMaster value);

        Task<string> PutStoreKeepingStatus(long grnid);
        //Task<string> PutGRNStatus(long grnid);

        Task<string> Delete(long id);
        Task<List<ViewStoreKeeping>> GetStoreKeepingList(StoreSearch obj);
        Task<string> GetMonthList();
        Task<string> GetYearList();
        Task<string> GetSessionYearList();
        Task<string> GetSupplierList();

        Task<string> GetNewRTSGRNNo();
        Task<string> PostRTSGRN(RTSGRNMaster value);
        Task<string> GetShortSessionYearList();
        Task<List<ViewRTSGRN>> GetRTSGRNList(StoreSearch obj);
        Task<JsonForStorekeepingList> LoadStore(StoreSearch _obj);
        Task<string> GetGRNListAgaistDate(StoreKeepingMaster _oStoreKeepingMaster);
        Task<StoreKeepingMaster> GetStoreKeepingNO_Session(StoreKeepingMaster _oStoreKeepingMaster);
        Task<string> DeleteRTSGRN(long id);
        Task<string> GetUser();

        Task<long> GetStoreKeepingId(long Grnid);
        Task<List<ViewStoreKeeping>> GetViewStoreKeeping(long StoreKeepingId);
        Task<string> GetRackList();
        Task<string> DeleteChild(long id,int userid);
        Task<string> GetRMList();
        Task<string> GetRMCategoryList();
        Task<string> GetRMSubCategoryList(long catid);
        Task<string> GetRMList(int scatid);
    }
}