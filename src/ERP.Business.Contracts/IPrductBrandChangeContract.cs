using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IPrductBrandChangeContract
    {
        
        Task<int> GetNewProductBrandChangeId();
        Task<string> Post(ProductBrandChange value);
        Task<int> CheckDuplicate(int value);
        Task<string> GetProductList(); 
        Task<string> GetProductBrandList();
        Task<JsonForProductBrandChangeList> LoadData(ProductBrandChangeSearch _obj);
        Task<int> Delete(int id);
        Task<string> GetUserList();
        Task<ViewProductStock> GetProductBrandChangeDetails(long FitemId, string GradeCode);
        Task<string> GetGradeCodeList();
        Task<string> PostBrandChangeByQR(ProductBrandChange value);
        Task<string> GetBrandList();
        Task<string> GetProductCodesByBrand(long brandid);
    }
}