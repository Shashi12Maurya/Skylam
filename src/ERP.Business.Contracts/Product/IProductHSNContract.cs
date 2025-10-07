
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IProductHSNContract
    {
        Task<List<ViewProductHSNDetails>> Get(); 
        Task<ViewProductHSNDetails> Get(int id);
        Task<string> GetProductTaxList();
        Task<List<ViewProductHSNDetails>> GetProductHSNList(string search);
        Task<int> GetNewProductHSNId();
        Task<int> CheckDuplicate(string value);
        Task<string> Post(ProductHSNDetails value);
        Task<string> Put(ProductHSNDetails value);
        Task<int> Delete(int id);
    }
}