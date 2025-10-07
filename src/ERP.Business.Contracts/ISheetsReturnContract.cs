using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface ISheetsReturnContract
    {
        Task<string> GetBuyerList();
        Task<string> ReturnEntry(SheetsReturnMaster value);
        Task<string> Post(SheetsReturnMaster value);
        Task<string> PostSheetsReturnStatus(SheetsReturnMaster value);
        Task<string> DeleteQR(SheetsReturnMaster value);
        Task<List<ViewSheetsReturnProductList>> ReturnedSheetsData(long sheetsreturnid);
        Task<JsonForSheetsReturnList> LoadData(SheetsReturnSearch _osearch);
        Task<List<ViewSheetsReturnQRList>> ReturnQRList(long sheetsReturnId);
        Task<string> DeleteReturnQR(string QRCode, long SheetsReturnId, int userId,long SheetsReturnChildId);
        Task<string> DeleteAllReturnSheets(long sheetsReturnId,int userid);
        //Task<string> DeleteReturnSheets(long sheetsReturnId, long productId);

        //Task<string> PostCompleteDispatch(DispatchMaster value);

        //Task<List<ViewDispatchProductListForScanForm>> DispatchedProductList(long dispatchmasterid);
        Task<string> DeleteDispatchedProduct(long dispatchmasterid, long fitemid, int quantity,int userid,string gradecode);
        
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
        Task<string> GetRefNoList(long BuyerId);
        //Task<List<ViewSaleOrderDetails>> GetOrderDetails(long[] orderids);
        //Task<List<ViewSaleOrderDetails>> GetOrderDetails(long orderid);
        Task<List<ViewBalanceOrderWithScanQty>> GetOrderDetails(long orderid);
        //Task<string> FillProduct(long[] orderids);
        Task<string> FillProduct(long orderid);
        Task<string> DeleteDispatch(long id);
        Task<string> GetDispatchData(long buyerid, long orderid);
        Task<JsonForSheetsReturnArtcleWise> ArticleWiseLoadData(SheetsReturnSearch _osearch);

    }
}