
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IProductIssueToSampleContract
    {
        
        Task<int> GetProductIssuetToSampleId();
        Task<string> Post(TblProductIssuetToSample value);
        Task<string> GetProductList();
        //Task<JsonForProductIssueToSampleList> LoadData(ProductIssuesToSampleSearch _obj);
        Task<JsonForProductIssueToSampleList> LoadData(ProductIssuesToSampleSearch _obj);
        Task<string> GetUserList();
        Task<int> Delete(int id);

    }
}