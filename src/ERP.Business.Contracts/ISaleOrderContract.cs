
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface ISaleOrderContract
    {
        Task<long> GetNewOrderMasterID();
        Task<long> GetOrderChildID();
        Task<string> GetProCategoryList();
        Task<string> GetProSubCategoryList(long pcategoryId);
        Task<string> GetProSubCategoryFromBuyer(long buyerid);
        Task<string> GetProductList(long subcategoryid);
        Task<string> GetFItemCodeList(long id);

        Task<string> GetPartyFItemList(long Partyid);

        Task<string> GetFitemDetails(long id);
        Task<SaleOrderMaster> CheckDuplicateOrder(string value);
        Task<string> GetProductDetails(long id);
        Task<string> BuyerList();
        //Task<int> CheckDuplicate(string value);
        //Task<List<ViewSaleOrder>> ViewSaleOrder();
        //Task<List<ViewSaleOrder>> GetViewSaleOrder(string search);
        Task<string> GetIssuedByList(int buyerId);
        Task<ViewSaleOrder> Get(long OrderMasterID);
        Task<List<ViewSaleOrderDetails>> GetSaleOrderChild(long OrderMasterID);
        Task<string> Post(SaleOrderMaster value);
        Task<string> Put(SaleOrderMaster value);
        //void Delete(int id);
        //void UpdateOrder(int id);
        Task<string> TransportList();
        Task<string> FOBCIFList();
        Task<string> PutOrderStatus(long OrderMasterID);

        Task<long> GetNewOrderShippingId();
        Task<ViewSaleOrder> GetShippingDetails(long OrderMasterID);
        Task<string> Post(OrderShippingDetails value);
        Task<string> Put(OrderShippingDetails value);

        Task<List<ViewSaleOrderDetails>> GetViewSaleOrder(OrderSearch SO);
        Task<string> GetBuyerCodeList();
        Task<string> GetMultiLevelSubCat(long catid);
        Task<string> GetSizeList(long fitemid);

        Task<List<ViewSaleOrderDetails>> GetOrderItems(long orderid);
        Task<List<ViewSaleOrderDetails>> GetSaleOrderPrint(long id);
        Task<string> PutRequestCancelStatus(SaleOrderMaster so);
        Task<string> PutRequestUndoStatus(SaleOrderMaster so);
        Task<string> PostShoesSale(SaleOrderMaster value);

        Task<string> PutShoesSale(SaleOrderMaster value);
        Task<List<SaleOrderChild>> GetOrderProductList(long ordermasterid);
        Task<List<ViewSaleOrderDetails>> GetOrderItemsDetail(long ordermasterid, long fitemid);
        Task<List<ViewProductSize>> GetProductSizeList(long fitemid);

        Task<double> GetFitemSizePrice(long id, int sizeid);

        #region orderStatus
        Task<string> GetOrderNoList(long buyerid);
        Task<List<ViewSaleOrderDetails>> GetOrderItemsDetails(long orderid);
        Task<List<ViewSaleOrderStatus>> GetOrderStatus(long orderid, long orderchildid);
        #endregion

        #region CloseFile     
        //Task<List<ViewSaleOrderDetails>> GetSaleOrderDetails(long orderid);
        Task<List<ViewBalanceOrderWithScanQty>> GetSaleOrderDetails(long orderid);
        Task<string> PostOrderSheetClose(OrderSheetClose value);
        Task<List<ViewSaleOrderSheetClose>> GetViewSaleOrderSheetClose(OrderSearch SO);
        Task<int> DeleteOrderSheetClose(int id);
        Task<string> GetOrderNoListForClose(long buyerid);
        #endregion

        Task<List<ViewBalanceOrderForWP>> GetViewBalanceOrderForWP(OrderSearch SO);
        Task<List<ViewBalanceOrderForDispatchReport>> GetViewBalanceOrderForDispatchReport(OrderSearch SO);
        Task<JsonForOrder> LoadPo(OrderSearch _obj);
        Task<JsonForBalWP> LoadDataBalWP(OrderSearch _obj);
        Task<JsonForBalDispatch> LoadDataBalDispatch(OrderSearch _obj);
        Task<JsonForCloseList> LoadDataCloseList(OrderSearch _obj);
        Task<string> GetProductList();
        Task<JsonForMasterOrder> LoadMasterData(OrderSearch _obj);
        Task<string> GetBuyerNameList();
        Task<ViewBuyerDetails> GetBuyerDetails(long buyerid);
        Task<string> GetBranchList();
        Task<ViewBranchDetails> GetBranchDetails(long id);
        Task<string> GetGradeCodeList();
        Task<string> FillTax();
        Task<double> GetTaxRate(int taxid);
        Task<SaleOrderMaster> GetOrderNo_Session(SaleOrderMaster _oSaleOrderMaster);
        Task<string> GetProductCodesByBrand(long brandid);
        Task<string> GetProductCodesByThickness(long thicknessid);
        Task<string> GetProductCodesByBrandAndThick(long brandid, long thicknessid);
        Task<string> BrandList();
        Task<string> PutApprovedStatus(SaleOrderMaster value);
        //Task<List<ViewSaleOrder>> OrderListForApproval();
        Task<List<ViewSaleOrder>> OrderListForApproval(OrderSearch _Obj);
        Task<string> GetSaleOrderList(long BuyerId);
        Task<List<ViewSaleOrderDetails>> OrderStockReservation(long OrderId);
        Task<string> Post(OrderStockReservationMaster value);
        Task<string> UnreserveStock(int orderid, int fitemid, int buyerid);
        //Task<List<ViewOrderStockReservation>> BalanceOrderForProduction(OrderSearch _obj);
        //Task<List<ViewBalanceOrderForProduction>> BalanceOrderForProduction(OrderSearch _obj);
        Task<JsonForBalanceOrderForProduction> BalanceOrderForProduction(OrderSearch _obj);
        Task<string> GetOrderListForPrdPlan();
        #region
        Task<string> PostOrderProduction(OrderProductionPriority value);
        Task<string> PutOrderProduction(OrderProductionPriority value);
        Task<long> GetNewOrderProductionPriorityId();
        Task<JsonForOrderProductionPriority> LoadDataOrder(OrderSearch _obj);
        Task<List<OrderProductionPriority>> Get();
        Task<OrderProductionPriority> Get(int id);

        Task<ViewOrderProductionPriority> ViewProductionPriority(long OrderProductionPriorityId);
        Task<string> Delete(int id);
        Task<List<ViewSaleOrderDetails>> OrderProductionPriorityList(long id);
        Task<string> OrderNoList(long buyerid);
        Task<string> GetOrderProductionList(long buyerid);
        #endregion
        Task<JsonForOrderVsStocks> LoadDataOrderVsStocks(OrderSearch _obj);
        Task<string> GetOrderNoList();
        Task<string> GetBrandList();
        Task<string> GetThicknessList();
        Task<string> GetProductCodeList();
        Task<string> GetMasterCodeList();
        Task<string> GetMasterFinishList();
        //Task<JsonForOrderBalForDispatch> LoadDataBalForDispatch(OrderSearch _obj);
        Task<List<ViewBalanceOrderWithScanQty>> LoadDataBalForDispatch(OrderSearch _obj);
        Task<string> GetAllProSubCategoryList();
        Task<string> GetFinishList();
        Task<string> GetItemCodeList();
        // Task<string> GetThicknessList();
        Task<string> UpdateScanQty(DispatchChild value);
        Task<string> Delete(int id, int userid);
        //Task<string> DeleteSaleOrder(int id, int userid);
        Task<string> UpdateOrderChild(SaleOrderChild value);
        Task<string> DeleteSaleOrderChild(int ordermasterid, int orderchildid);
        Task<string> GetMasterFinish();
        Task<string> PostOrderChild(SaleOrderChild value);
        Task<string> UpdateSaleOrderMaster(SaleOrderMaster value);
        Task<string> GetFactoryList();
        Task<string> CancelOrder(long orderid, int userid,string remarks);
        Task<string> GetColorList();
        Task<string> UpdateSaleOrderRecord(SaleOrderMaster value);
        Task<string> GetTax(int taxid);
    }
}