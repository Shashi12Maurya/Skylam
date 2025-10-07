using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IProductTaxContract
    {
        Task<List<ProductTaxDetails>> Get();
        Task<ProductTaxDetails> Get(int id);
        Task<List<ProductTaxDetails>> GetProductTaxList(string search);
        Task<int> GetNewProductTaxId();
        Task<int> CheckDuplicate(string value);
        Task<string> Post(ProductTaxDetails value);
        Task<string> Put(ProductTaxDetails value);
        Task<int> Delete(int id);
        
    }
}