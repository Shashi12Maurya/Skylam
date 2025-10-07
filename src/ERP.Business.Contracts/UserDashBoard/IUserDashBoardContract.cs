using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IUserDashBoardContract
    {
        Task<string> GetUserList();
        Task<string> Post(List<TblUserDashBoard> value);
        Task<List<TblDashBoardPoint>> GetUserDashBoardList();
        Task<List<ViewUserDashBoard>> GetUserAssignedDashBoardList(int id);
        Task<string> RemoveUserAssignedDashBoard(List<TblUserDashBoard> value);
        Task<List<ViewDashBoardRMMinLevel>> GetDashBoardRMMinLevel();
        Task<List<ViewDashBoardDelayedOrder>> GetDashBoardDelayedOrder();
        Task<List<ViewOrderStatus>> GetDashBoardUpcomingOrder();
        Task<List<ViewPOBalance>> GetDashBoardUpcomingPO();
        //Task<List<ViewDashBoardProcessDelay>> GetDashBoardForProcessDelay();
        //Task<List<ViewOrderConfirmationDaysForDash>> GetOrderConfirmationDaysForDashboard();
        //Pragya
        Task<List<ViewPOBalance>> GetDashBoardPOBalance();
        Task<List<ViewSaleOrderDetails>> SaleOrderDetailsForOrderStatus();
        //Task<List<ViewProductionJobworkDetails>> JobworkForOrderStatus();
        Task<List<ViewTodayDispatchSummary>> GetDashBoardTodayDispatchSummary();
        Task<List<ViewProductStock>> GetDashBoardMinMaxLevelReport();

        Task<List<ViewProductStockMasterFinishWise>> GetViewProductStockMasterFinishWise();
        Task<List<ViewProductStockThicknessWise>> GetViewProductStockThicknessWise();
        Task<List<ViewProductStockCatWise>> GetViewProductStockCatWise();

        Task<List<ViewScanTrend>> GetViewScanTrend();
        Task<List<ViewOngoingPacking>> GetViewOngoingPacking();
        Task<List<ViewSaleTrend>> GetViewSaleTrend();
        Task<List<ViewSaleMonthWise>> GetViewSaleMonthWise();
    }
}