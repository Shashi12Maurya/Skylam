
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IProductMovementContract
    {
        Task<string> GetItemCodeList();
        //Task<JsonForProductMovementList> LoadData(ProductMovementSearch _osearch);
        //Task<List<ViewProductMovement>> LoadData(ProductMovementSearch _Obj);
        Task<List<ArticleMovementDto>> LoadData(ProductMovementSearch _Obj);
		Task<string> GetProductList();
        Task<string> GetProCategoryList();
        Task<string> GetAllProSubCategoryList();


    }
}