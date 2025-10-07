using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface ISalesOrderPendingReportContract
    {
        Task<string> GetBuyerList();
        Task<string> GetOrderNoList();
        Task<string> GetBrandList();
        Task<string> GetFinishList();
        Task<string> GetSalesMenList();
        Task<JsonForSalesOrderPendingReport> LoadData(MISSearch _osearch);
    }
}