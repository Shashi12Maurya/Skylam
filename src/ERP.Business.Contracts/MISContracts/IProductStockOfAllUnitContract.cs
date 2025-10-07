
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IProductStockOfAllUnitContract
    {
        Task<string> GetGradeCodeList();
        Task<string> GetProCategoryList();
        Task<string> GetAllProSubCategoryList();
        Task<string> GetProductStatusList();
        Task<string> GetBrandList();
        Task<string> GetFinishList();
        Task<string> GetThicknessList();
        Task<string> GetItemCodeList();
        Task<string> GetMasterFinishList();
        Task<string> GetAllUnitName();
        Task<JsonForProductStockOfAllUnit> LoadProductStockOfAllUnit(MISSearch _osearch);
    }
}