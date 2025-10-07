
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IProductLedgerContract
    {
        Task<string> GetProductList();
        Task<List<ProductLedgerView>> GetViewProductLedger(ProductLedgerSearch _search);
    }
}