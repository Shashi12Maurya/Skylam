using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IDispatchContract
    {
        Task<string> GetBuyerList();
        Task<string> GetNewDispatchNo();
        Task<string> Post(DispatchMaster value);
        Task<string> PostCompleteDispatch(DispatchMaster value);
        Task<JsonForDispatchList> LoadData(DispatchSearch _osearch);
        Task<List<ViewDispatchProductListForScanForm>> DispatchedProductList(long dispatchmasterid);
        Task<string> DeleteDispatchedProduct(long dispatchmasterid, long fitemid, int quantity, int userid, string gradecode);
        Task<string> DeleteQR(DispatchMaster value);
        Task<string> GetProductList(int subcatid);
        Task<string> GetGradeList();
        //Task<string> GetDispatchMasterDetails(long buyerid, string orderno);
        Task<string> GetDispatchMasterDetails(long buyerid, long orderid);
        Task<JsonForDispatchReportArticleWise> LoadDataDispatchReportArticleWise(DispatchSearch _osearch);
        Task<string> GetBrandList();
        Task<string> GetFinishList();
        Task<string> GetProCategoryList();
        Task<string> GetAllProSubCategoryList();
        Task<string> GetProductStatusList();
        Task<string> GetThicknessList();
        Task<string> GetMasterFinishList();
        Task<string> GetItemCodeList();
        Task<string> GetSaleOrderList(long BuyerId);
        //Task<List<ViewSaleOrderDetails>> GetOrderDetails(long[] orderids);
        //Task<List<ViewSaleOrderDetails>> GetOrderDetails(long orderid);
        //Task<List<ViewBalanceOrderWithScanQty>> GetOrderDetails(long orderid);
        Task<List<ViewBalanceOrderWithDispatchQty>> GetOrderDetails(long orderid);
        //Task<string> FillProduct(long[] orderids);
        Task<string> FillProduct(long orderid);
        Task<string> DeleteDispatch(long id,int userid);
        Task<string> GetDispatchData(long buyerid, long orderid);
        Task<List<ViewDispatchQR>> DispatchedQRList(long dispatchmasterid);
        Task<JsonForDispatchCompleteReportArticleWise> LoadDataDispatchCompleteReportArticleWise(DispatchSearch _osearch);
        Task<string> GetDispatchNoList();
        Task<string> PostMultipleDispatch(DispatchMaster value);
        Task<string> GetCurrStock(long productid, string grade);
    }
}