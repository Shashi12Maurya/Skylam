
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface ISuperAdminDashBoardContract
    {
        Task<SaleOrderDashboardModel> GetSalesDashboard();
        Task<List<ViewSaleTrend>> GetViewSaleTrend();
        Task<List<ViewSaleMonthWise>> GetViewSaleMonthWise();
        Task<List<ViewBalanceOrderWithSumQty>> GetUpdatedOrderList();
        Task<ProductionDashboardModel> GetProductionDashboard();
        Task<List<ProductionDashboard_QCTrendModel>> GetViewQCTrend();
        Task<FinishGoodsDashboardModel> GetFGInventoryDashboard();
        Task<List<ViewProductStockThicknessWise>> GetViewProductStockThicknessWise();
        Task<List<ViewProductStockMasterFinishWise>> GetViewProductStockMasterFinishWise();
        Task<List<ViewDashBoardRMMinLevel>> GetDashBoardRMMinLevel();
        Task<RMStockSummaryModel> GetRMInventoryDashboard();
        //Task<List<RMStockConsumptionSummary>> GetRMMinimumLevelReport();
        Task<List<RMStockConsumptionSummary>> GetRMMinimumLevelReport(int consumptionDays);
        Task<List<CategoryWiseQCSummaryForPRDDashBoard>> GetPRDCatWiseReport();
        //Task<List<BelowAvgDispatchReportModel>> GetBelowAvgDispatchReport();
        Task<List<BelowAvgDispatchReportModel>> GetBelowAvgDispatchReport(int dispatchDays, int stockDays);
        Task<List<ViewProductStockCatWise>> GetViewProductStockChart();
        Task<List<CategoryWiseQCSummaryForPRDDashBoard>> GetViewCatWiseChart();
        Task<List<ViewProductStockCatWise>> GetProductCateStockWiseReport();
        Task<List<ViewRMReorderLevelReport>> GetRMMinimumLevelManualReport_Partial();

    }
}