
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IRMWiseSalesContract
    {
        Task<string> GetBuyerNameList();
        Task<string> GetFactoryList();
        Task<JsonForRMWiseSales> LoadRMWiseSalesReport(MISSearch SO);
        Task<string> GetSalesMenList();
        Task<List<ViewSalesMenMonthly>> GetSalesMenMonthly();
    }
}