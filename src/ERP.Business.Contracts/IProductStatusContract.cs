
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IProductStatusContract
    {
        Task<int> Delete(int id);
        Task<int> GetNewProductStatusId();
        Task<string> Post(ProductStatus value);
        Task<string> Put(ProductStatus value);
        Task<List<ProductStatus>> Get();
        Task<ProductStatus> Get(int id);
        Task<List<ProductStatus>> GetProductStatusList(string search);
        Task<int> CheckDuplicate(string value);
    }
}