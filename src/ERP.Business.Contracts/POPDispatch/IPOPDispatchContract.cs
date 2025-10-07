using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IPOPDispatchContract
    {
        Task<string> GetBuyerList();
        Task<string> GetPOPItemsForDispatch();
        Task<string> GetNewDispatchNo();
        Task<string> Post(POPDispatchMaster value);
        Task<string> PostCompletePOPDispatch(POPDispatchMaster value);
        Task<List<ViewPOPDispatchProductListForScanForm>> POPDispatchedProductList(long dispatchmasterid);
        Task<JsonForPOPDispatchList> LoadData(POPDispatchSearch _osearch);
        Task<string> GetPOPDispatchNoList();
        Task<string> DeletePOPDispatchedProduct(long dispatchmasterid, long fitemid, int quantity,string gradecode);
        Task<string> DeleteQR(POPDispatchMaster value);
        Task<string> GetProductList(int subcatid);
        Task<string> GetGradeList();
        Task<JsonForDispatchReportArticleWise> LoadDataDispatchReportArticleWise(DispatchSearch _osearch);
        Task<string> GetBrandList();
        Task<string> GetFinishList();
        Task<string> GetProCategoryList();
        Task<string> GetAllProSubCategoryList();
        Task<string> GetProductStatusList();
        Task<string> GetThicknessList();
        Task<string> GetMasterFinishList();
        Task<string> GetItemCodeList();
        Task<string> DeletePOPDispatch(long id);
        Task<string> GetPOPDispatchData(long buyerid);
        Task<List<ViewPOPDispatchQR>> POPDispatchedQRList(long dispatchmasterid);
        Task<JsonForDispatchCompleteReportArticleWise> LoadDataDispatchCompleteReportArticleWise(DispatchSearch _osearch);
        Task<string> PostMultipleDispatch(DispatchMaster value);
        Task<JsonForPOPStockList> LoadPOPStockData(POPDispatchSearch _osearch);
    }
}