using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IBatchRecipeContract
    {
        Task<string> Delete(long id);
        Task<string> GetCompositionList();
        Task<List<CH_ViewBatchComposition>> GetBatchCompositionDetails(int compositiontypeid);
        Task<string> GetRawMaterialList();
        Task<long> GetNewChildId();
        Task<string> Post(CH_BatchCompositionChild value);
        Task<string> Put(CH_BatchCompositionChild value);
        Task<string> MasterPost(CH_BatchCompositionMaster value);
    }
}