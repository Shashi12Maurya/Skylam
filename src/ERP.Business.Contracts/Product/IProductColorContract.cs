
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IProductColorContract
    {
        Task<int> Delete(int id);
        Task<int> GetNewProductColorId();
        Task<string> Post(ProductColorDetails value);
        Task<string> Put(ProductColorDetails value);
        Task<List<ProductColorDetails>> Get();
        Task<ProductColorDetails> Get(int id);
        Task<List<ProductColorDetails>> GetProductColorList(string search);
        Task<int> CheckDuplicate(string value);
    }
}