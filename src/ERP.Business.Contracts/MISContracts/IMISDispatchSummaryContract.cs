
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IMISDispatchSummaryContract
    {
        Task<string> GetBuyerList();
        Task<List<ViewDispatchSummaryDateBuyerWise>> GetDispatchDateBuyerWise(MISSearch _osearch);
    }
}