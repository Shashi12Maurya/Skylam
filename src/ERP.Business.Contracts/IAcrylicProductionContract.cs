
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IAcrylicProductionContract
    {        
        Task<long> GetNewAcrylicProductionId();
        Task<string> Post(TblAcrylicProduction value);       
        Task<string> GetProductForFolder();
        Task<string> GetRackList(long storeid);
        Task<JsonForAcrylicProductionList> ProductionLoadData(AcrylicProductionSearch _osearch);
    }
}