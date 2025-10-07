using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IProductionScrapContract
    {
      
        Task<string> GetShiftList();
        Task<string> GetRMScrapList();
        Task<long> GetNewProductionScrapId();
        Task<string> Put(TblProductionScrap value);
        Task<string> Post(TblProductionScrap value);
        Task<JsonForPRDScrap> LoadData(ScrapProcessSearch SP);
        Task<ViewProductionScrapList> GetProductionScrap(long id);
        Task<string> Delete(long id);
        Task<string> GetPressList();

    }
}