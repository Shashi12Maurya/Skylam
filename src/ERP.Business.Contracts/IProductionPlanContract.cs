using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IProductionPlanContract
    {
        Task<string> GetPressList();
        Task<long> GetNewLoadNo();
        Task<long> GetNewPRDID();
        Task<string> GetDayLiteList();
        Task<string> GetProductList(long subcategoryid);
        Task<string> GetMasterFinishList();
        //Task<string> GetMasterFinishList(long productid);
        Task<string> GetThicknessList(long productid);
        Task<APIPostResponse> Post(ProductionPlanMaster value);
        //Task<List<ViewBalanceOrderWithScanQty>> GetBalanceOrderForProduction(string search, ProductionPlanSearch _osearch);
        //Task<List<ViewBalanceOrderForProduction>> GetBalanceOrderForProduction(ProductionPlanSearch _osearch);
        Task<List<ViewProductionPlanDetails>> GetDayLitePlan(int sideid, int pressid);
        Task<string> GetProductionSideList();
        Task<JsonForProductionPlanMasterList> LoadProductionPlanMasterData(ProductionPlanSearch _osearch);
        Task<ViewProductionPlanMaster> GetProductionPlanMasterDetails(long productionplanid);
        Task<List<ViewProductionPlanDetails>> GetProductionPlanDetails(long productionplanid);
        Task<APIPostResponse> Put(ProductionPlanMaster value);
        Task<string> Delete(long id,int userid);
        Task<string> GetOrderListForPrdPlan();
        Task<string> FillProduct(long orderid);
        Task<List<ViewProductionPlanPackDetails>> ViewPrdPackDetails(long productionPlanId);
        Task<string> PostPrdPlanPackDetails(List<ProductionPlanPack> value);
        Task<string> GetShiftList();
        Task<string> GetTissueOrBarrierList();
        Task<string> GetRangeList();
        Task<string> GetRCList();
        Task<string> GetErrorCodeList();
        Task<List<TblDayLite>> GetDayLiteDetails();
        //Task<List<ViewBalanceOrderForProduction>> GetOrderSearch(int FinishId, int OrderId, int ProductId, int ThicknessId,int MasterFinishId);
        Task<JsonForProductionOrderSearch> GetOrderSearch(ProductionPlanSearch _osearch);
        Task<string> GetMasterFinish();
        Task<string> GetPRDIdList();
        Task<string> PostProductionQC(List<ProductionPlanQC> value);
        Task<string> GetThicknessList();
        Task<string> UpdatePrdStatus(long productionid,int userid);
        //Task<string> GetLoadNo(long pressid, long sideid);
        Task<string> GetLoadNo(long pressid);
        Task<string> DeleteProductionChild(long prdchildid);
        Task<List<ViewProductionPlanDetails>> GetDayLitePlanForEdit(long sideid, long pressid, long PRDId);
        Task<List<ViewProductionPlanDetails>> GetRunningDayLite(int pressid);
        Task<JsonForQuartineStockList> LoadQuartineStockList(ProductionPlanSearch _osearch);
        Task<string> GetProductByMFinish(long mfid);
        //Task<APIPostResponse> UpdatePRDPlanChild(ProductionPlanChild value);
        Task<string> UpdatePRDPlanChild(ProductionPlanChild value);
        Task<string> UpdateRemarks(long PRDPlanId, string remarks);
        Task<string> GetPRDReportTypeList();
        Task<string> GetItemCodeList();
        Task<string> GetProductCodesByItemCode(string itemcode);
        Task<string> MoveToNextLoad();
        Task<JsonForProductionPlanArticleWiseList> LoadProductionPlanArticleWiseData(ProductionPlanSearch _osearch);
        Task<string> GetOrderNoList();
        Task<string> GetBuyerCodeList();
    }
}