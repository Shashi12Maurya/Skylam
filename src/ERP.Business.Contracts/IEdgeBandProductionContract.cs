using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IEdgeBandProductionContract
    {
        Task<string> GetProductForEdgeBand();
        Task<APIPostResponse> Post(TblFolderProduction value);
        Task<double> GetStock(long edgebandid);
        Task<JsonForEdgeBandProductionList> EdgeBandProductionLoadData(EdgeBandProductionSearch _osearch);
    }
}