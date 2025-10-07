
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IMISDispatchContract
    {
        Task<string> GetBuyerList();
        Task<JsonForMISDispatchList> LoadData(MISSearch _osearch);
    }
}