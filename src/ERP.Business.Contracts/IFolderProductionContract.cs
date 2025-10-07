
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IFolderProductionContract
    {        
        Task<int> GetNewProductOpStockId();
        Task<string> Post(TblFolderProduction value);       
        Task<string> GetProductForFolder();
        Task<string> GetRackList(long storeid);
        Task<string> GetUserList();
        Task<string> GetBrandList();
        Task<string> GetFinishList();
        Task<string> GetProCategoryList();
        Task<string> GetAllProSubCategoryList();
        Task<string> GetProductStatusList();
        Task<string> GetThicknessList();
        Task<string> GetMasterFinishList();
        Task<string> GetItemCodeList();
        Task<JsonForFolderStockList> LoadData(FolderPromotionalSearch _osearch);
        Task<JsonForProductionList> ProductionLoadData(FolderPromotionalSearch _osearch);
        Task<string> GetProductList(long subcategoryid);
    }
}