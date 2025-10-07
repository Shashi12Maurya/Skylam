
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IProductUnitContract
    {
        Task<int> Delete(int id);
        Task<int> GetNewProductUnitId();
        Task<string> Post(ProductUnitDetails value);
        Task<string> Put(ProductUnitDetails value);
        Task<List<ProductUnitDetails>> Get();
        Task<ProductUnitDetails> Get(int id);
        Task<List<ProductUnitDetails>> GetProductUnitList(string search);
        Task<int> CheckDuplicate(string value);
        //string Authstring { get; set; }
        //public string Authstring { get; set; }
    }
}