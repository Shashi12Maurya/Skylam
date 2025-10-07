using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IProductOpeningStockContract
    {
        Task<string> GetProductList();
        Task<string> GetProductCodeList();
        Task<string> GetStoreList();
        Task<string> GetRackList(long storeid);
        Task<List<ViewProductOpStockDetails>> GetProductOpStockDetails(long productid);
        Task<string> Post(ProductOpStockDetails value);
       // Task<string> PostGenerateProductQRCode(ProductOpStockDetails value);
        Task<string> PostGenerateProductQRCode(ReturnSheetsGenerateQRModel value);
        //Task<List<ViewProductOpStockDetails>> ProductOpStockList(ProductOpStockSearch _osearch);
        Task<List<ViewProductOpStockDetails>> QRCodeDetails(string BatchNo, long rackid, long productid, string gradecode);
        Task<string> Delete(string batchno,int userid, long productid, long rackid);
        Task<string> DeleteQRCode(int id, int userid);
        Task<int> CheckQRCode(string QRCode);
        Task<string> CheckRackNo(string RackQRCode);   
        Task<string> CheckProductCode(string ProductQRCode);
        Task<string> GetUserList();
        Task<JsonForProductOpStockList> LoadData(ProductOpStockSearch _osearch);
        Task<JsonForProductStockList> LoadProductStockData(ProductOpStockSearch _osearch);
        Task<List<ViewOpStockDetails>> Get();
        Task<OpeningStockDetails> Get(int id);
        Task<List<ViewOpStockDetails>> GetViewOpStockDetails(string search);
        Task<long> GetNewOpStockId();
        Task<string> GetRMCategoryList();
        Task<string> GetRMSubCategoryList(long catid);
        //Task<string> GetRMList(int scatid);
        Task<string> GetSupplierList(long ritemid);  
        Task<string> Put(ProductOpStockDetails value);
        Task<string> PutProductMoveAwayByQR(ProductOpStockDetails value);
        Task<ViewProductOpStockDetails> ProductBarcodeDetails(string ProductQRCode);
        Task<int> GetIsBatchOfRM();
        Task<string> RMSuppRate(long rmid, long suppid);
        Task<string> UpdateOPStockRate(List<OpeningStockDetails> value);
        //Task<string> MoveRack(long[] ids,long rackid);
        Task<string> MoveRack(List<ProductOpStockDetails> value);
        Task<string> GetGradeCodeList();
        Task<string> PutGradeChangeByQR(ProductOpStockDetails value);
        Task<string> GetBrandList();
        Task<string> GetFinishList();
        Task<JsonForProductStockList> LoadMinMaxLevelData(ProductOpStockSearch _osearch);
        Task<string> CheckProductQRCode(string QRCode);
        Task<string> DeleteProductByQR(ProductOpStockLog value);
        Task<string> GetProCategoryList();
        Task<string> GetAllProSubCategoryList();
        Task<string> GetProductStatusList();
        Task<JsonForProductMinLevelReport> LoadMinimumLevelData(ProductOpStockSearch _osearch);
        Task<string> GetThicknessList();
        Task<string> GetMasterFinishList();
        Task<string> GetItemCodeList();
        Task<JsonForDeleteProductStockList> LoadProductStockQRData(ProductOpStockSearch _obj);
        Task<JsonForProductGradeChange> LoadProductGradeChangeData(ProductOpStockSearch _obj);
        Task<JsonForProductRackChange> LoadProductRackChangeData(ProductOpStockSearch _obj);
        Task<ViewProductOpStockDetails> GetQRCodeList(string QRCode);
        Task<ViewDispatchDeatils> GetDispatchList(string QRCode);
        Task<string> GetProductCodesByItemCode(string itemcode);
        Task<string> GetQcScanVerified(string QRCode, int VerifiedBy);
     
        Task<string> GetQcScanVerified(string QRCode, int VerifiedBy, long ErrorCodeId, string GradeCode);
        Task<string> ErrorCodeList();
        Task<string> GetSourceOfQRList();
        Task<string> GetBuyerList();
        Task<string> GetRefNoList(long BuyerId);
        Task<string> PostQCVerify(ProductionQCVerifyMaster value);
        //Task<long> GetNewQCId();
        Task<string> GetNewQCId();
        Task<JsonForProductionQCVerified> LoadQCVerifiedData(ProductOpStockSearch _obj);
        Task<string> UpdateQCStatus(ProductionQCVerifyMaster value);
        Task<string> GetRemarks();
        Task<List<ViewProductionQCVerifyDetails>> QRListAfterQC(long QCVerifyId);
        Task<string> GetPressList();
        Task<string> GetPRDReportTypeList();
        Task<JsonForProductionReport> LoadProductionReport(ProductOpStockSearch _osearch);
        Task<string> RemoveQR(ProductionQCVerifyChild value);
        Task<JsonForBalanaceQRForQC> LoadBalanceQRForQC(ProductOpStockSearch _osearch);
        Task<JsonForProductionQCItemWise> LoadQCItemWiseData(ProductOpStockSearch _obj);
        Task<string> BuyerList();
        Task<string> QCIdList();
        Task<string> UpdateQRStatus(string qrcode,int userid);
        Task<List<ProductionQCVerifyMaster>> GetQCVerifyMasterDetails();
        Task<string> GetQCDetails(long QCId);
        Task<string> BackInStock(string QRCode);

    }
}