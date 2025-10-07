using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IScrapProcessContract
    {
      
        Task<string> GetShiftList();
        Task<string> GetRMList();
        Task<ScrapProcessMaster> GetProcessNo_Session(ScrapProcessMaster _oScrapProcessMaster);
        Task<long> GetNewProcessrMasterID();
        Task<long> GetProcessChildID();
        Task<string> Post(ScrapProcessMaster value);
        Task<JsonForScrapProcess> LoadScrapProcess(ScrapProcessSearch SP);
        Task<string> Delete(long id);


    }
}