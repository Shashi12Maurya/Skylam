using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface ISPLHPRDPlanContract
    {
      
        Task<string> GetPressList();
        Task<string> GetProductList();
        Task<SPLH_PRDPlanMaster> GetPlanNo_Session(SPLH_PRDPlanMaster _oSPLH_PRDPlanMaster);
        Task<long> GetNewPlanMasterID();
        Task<long> GetPlanChildID();
        Task<string> Post(SPLH_PRDPlanMaster value);
        Task<string> Put(SPLH_PRDPlanMaster value);
        Task<JsonForPRDPlan> LoadPRDPlanList(ScrapProcessSearch SP);
        Task<string> Delete(long id);
        Task<ViewProductForList> GetRMDetails(long ProductId);
        Task<List<ViewSPLH_PRDPlanDetailsList>> GetSPLHPRDPlan(long id);
        Task<string> UpdatePrdStatus(long prdPlanId, int userid);

    }
}