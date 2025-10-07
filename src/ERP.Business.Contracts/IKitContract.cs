using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IKitContract
    {
      
        Task<string> GetProductList();
        Task<long> GetKitChildID();
        Task<string> Post(KitMaster value);
        Task<long> GetNewKitMasterID();
        Task<JsonForKit> LoadKitList(KitSearch PS);
        Task<string> Delete(long id);
        Task<string> GetKitList();
        Task<List<ViewKitDetailsList>> GetKitChildList(long KitMasterID);
        Task<long> GetKitPRDChildID();
        Task<long> GetNewKitPRDMasterID();
        Task<string> PostKitPRD(DailyKitPRDMaster value);
        Task<List<ViewKitDetailsList>> KitChildList(long kitMasterID);
        Task<JsonForDailyKitPRD> DailyKitPRDData(KitSearch PS);
        Task<List<ViewDailyKitPRDDetails>> GetDailyKitPRDChildList(long dailyKitPRDMasterID);
        Task<string> DailyPRDDelete(long id);
        Task<List<ViewKitDetailsList>> GetProductKitList(long FItemId);
        Task<string> Put(KitMaster value);
    }
}