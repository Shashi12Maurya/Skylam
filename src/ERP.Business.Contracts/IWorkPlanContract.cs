using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IWorkPlanContract
    {
        Task<List<ViewWorkPlan>> Get();
        Task<ViewWorkPlan> Get(long Poid);
        Task<List<ViewWorkPlanChild>> GetWorkPlanDetails(long planid);
        Task<List<ViewSaleOrder>> SaleOrderRecord();

        Task<string> GetBuyerCodeList();

        Task<string> GetContractorList();
        Task<string> GetActiveContractorList();
        Task<string> GetPayableContractorList();

        Task<List<ViewWorkPlanChild>> GetOrderItemsForBalance(long orderid);
        Task<List<ViewWorkPlanBOM>> GetWorkPlanRMDetails(long planid);

        Task<string> GetProcessList();
        Task<string> GetProcessListForPayment();

        Task<string> GetPlanNoList();
        Task<List<ViewProcessExecutionMaster>> ProcessList(ProcessSearch PS);
        Task<List<ViewProcessListForContractorPayment>> GetProcessListForContractorPayment(ProcessSearch PS);
        Task<List<ViewProcessRecvMaster>> ProcessRecvList(ProcessSearch PS);

        Task<List<ViewWIP>> GetViewWIP(ProcessSearch PS);

        Task<List<ViewWIP>> WipList(ProcessSearch PS);
        Task<long> GetNewContractorPaymentId();
        Task<long> GetNewContractorPaymentChildId();
        Task<long> GetNewContractorAdvanceId();
        Task<string> PutReview(long PRMasterId);
        Task<string> PutWPProcessCharge(long PRMasterId, double ProcessCharge);

        Task<string> PostContractorPayment(ContractorPayment value);
        Task<ViewContractorBalance> GetContractorBalance(long contractorid);
        Task<string> PostContractorAdvance(ContractorAdvanceDetails value);

        Task<List<ViewContractorPayment>> GetContractorPaymentList(WorkPlanSearch WS);
        Task<List<ViewContractorPayment>> GetContractorPaymentPrint(long contractorpaymentid);

        Task<List<ViewContractorAdvanceDetails>> GetContractorAdvanceList(WorkPlanSearch WS);
        Task<List<ViewContractorAdvanceDetails>> GetContractorAdvancePrint(long contractoradvanceid);

        //Task<List<ViewWorkPlanChild>> GetViewWorPlan(WorkPlanSearch WP);

        //Task<long> GetNewTableId();
        //Task<string> PostTempTableDetails(List<TempTableDetails> value);

        Task<List<ViewProductListForProcessCharge>> ProductListForProcessCharge(WorkPlanSearch PS);
        Task<string> PostProcessCharge(List<ProcessChargeDetails> value);

        Task<WorkPlanChild> GetProductDetail(long fitemid);

        Task<List<ViewWIP>> GetProductionFlowStatus(ProcessSearch PS);
        Task<List<ViewProductStock>> FinishGoodsStockList(ProcessSearch PS);

        // Task<List<ViewProcessBOM>> GetViewProcessBOM(long prmasterid);

        Task<string> GetProductList(long subcategoryid);
        Task<List<ViewProductComponent>> GetViewProductComponentList(long fitemid);
        Task<List<ViewProductProcessDetails>> ProductProcessListForCharge(long fitemid);
        Task<string> PostProductProcessCharge(List<ProductProcessCharge> value);
        Task<List<ProductProcessCharge>> GetProductProcessCharge(long fitemid, int sizeid);
        Task<List<ViewProductProcessCharge>> GetProductProcessCharge(long fitemid);
        Task<string> GetProductionProcessDetails(long processid);
        Task<string> GetProductSizeList(long fitemid);
        Task<ViewContractorDetails> GetContractorRecord(long id);
        Task<List<ViewSaleOrderWPStatus>> GetSaleOrderWPStatus(ProcessSearch PS);


        Task<List<ViewProcessRecvMaster>> GetWeeklyProduction(ProcessSearch PS);
        Task<List<ViewProcessRecvMaster>> GetMonthlyProduction(ProcessSearch PS);
        Task<string> GetMonthList();
        Task<string> GetYearList();
        Task<List<ViewRunningProcessReport>> GetRunningProcessList(ProcessSearch PS);

        Task<List<ViewOrderStatus>> GetOrderStatus(ProcessSearch PS);
        Task<List<ViewProductProcess>> GetViewProductProcess(ProcessSearch PS);

        Task<List<ProcessExecutionMaster>> GetProcessExecutionMaster(ProcessSearch PS);

        //Task<string> DeletePR(long PRMasterId);
        // Task<string> DeletePRRecv(long PRRecvId);
        Task<List<ViewBalProcessForSupervisor>> BalProcessForSupervisorList(ProcessSearch PS);

        Task<JsonForProcessRecv> LoadPo(ProcessSearch _obj);
        Task<JsonForFloor> LoadDataForFloor(ProcessSearch _obj);
        Task<JsonForContractorPayment> LoadDataContractorPayment(WorkPlanSearch _obj);
        Task<JsonForProcessRecvMaster> LoadDataMonthlyProduction(ProcessSearch _obj);


        Task<string> GetPRRecvNoWithProcessList(long planid);
        Task<string> PostScrapUses(TblProductionScrapUses value);
        Task<List<ViewScrapUsesList>> GetScrapUsesList(ProcessSearch PS);
        Task<string> DeleteScrapUses(long id);
        Task<List<ViewProductionSummary>> GetProductionSummary(ProcessSearch PS);
       
    }
}