
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface ILessSupplyContract
    {
        Task<string> GetBuyerCodeList();
        Task<string> GetProductList(long subcategoryid);

        Task<string> GetProCategoryList();
        Task<string> GetItemCodeList();
        Task<string> GetOrderNoList(long buyerid);
        Task<string> GetProductCodeList(long subcatId);
        Task<string> GetProSubCategoryList(long pcategoryId);
        Task<JsonForLessSupply> LoadLessSupplierList(LessSupplySearch _obj);
    }
}