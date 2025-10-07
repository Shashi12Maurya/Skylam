using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IProcessRecvContract
    {
        Task<string> GetBuyerCodeList();
        Task<string> GetContractorList();
        Task<string> GetProcessList();
        Task<string> GetPlanNoList();
        Task<List<ViewProcessExecution>> GetProcessListForRecv(ProcessSearch PS);
        Task<string> GetProcessOfWP(long planid);
        Task<string> PostProcessRecv(ProcessRecvMaster value);
        Task<List<ViewProcessRecvMaster>> ProcessRecvList(ProcessSearch PS);
        Task<string> GetProcessNoListForProcessRecv();
        Task<ViewProcessExecution> GetProcessBalQty(SearchModel SM);
        Task<string> DeletePRRecv(long PRRecvId);
        Task<JsonForProcessRecv> LoadPo(ProcessSearch _obj);
    }


}