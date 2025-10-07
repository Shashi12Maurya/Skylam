using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.SuperAdminDashBoard.Models;
using ERP.Web.Areas.UserDashBoard.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Web.Areas.SuperAdminDashBoard.Controllers
{
    [AuthLogin]
    [Area("SuperAdminDashBoard")]
    public class SuperAdminDashBoardController : Controller
    {
        SaleOrderDashboardModel _oSaleOrderDashboardModel = new SaleOrderDashboardModel();
        ProductionDashboardModel _oProductionDashboardModel = new ProductionDashboardModel();
        SuperAdminDashBoardModel _oSuperAdminDashBoardModel = new SuperAdminDashBoardModel();
        FinishGoodsDashboardModel _oFinishGoodsDashboardModel = new FinishGoodsDashboardModel();
        RMStockSummaryModel _oRMStockSummaryModel = new RMStockSummaryModel();
        IHostingEnvironment _env;
        ISuperAdminDashBoardContract _icontract;

        public SuperAdminDashBoardController(IHostingEnvironment env, ISuperAdminDashBoardContract contract)
        {
            _env = env;
            _icontract = contract;
        }
        public ActionResult SuperAdminDashboard()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "SuperAdminDashboard: " + ex.Message });
            }
        }
        public ActionResult SalesDashboard()
        {
            try
            {
                _oSaleOrderDashboardModel = new SaleOrderDashboardModel();
                _oSaleOrderDashboardModel = _icontract.GetSalesDashboard().Result;
                return View(_oSaleOrderDashboardModel);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "SalesDashboard: " + ex.Message });
            }
        }
        public ActionResult GetViewSaleTrend()
        {
            try
            {
                List<ViewSaleTrend> result = new List<ViewSaleTrend>();
                result = _icontract.GetViewSaleTrend().Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "GetViewSaleTrend: " + ex.Message });
            }
        }
        public ActionResult GetViewSaleMonthWise()
        {
            try
            {
                List<ViewSaleMonthWise> result = new List<ViewSaleMonthWise>();
                result = _icontract.GetViewSaleMonthWise().Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "GetViewSaleTrend: " + ex.Message });
            }
        }
        public ActionResult GetUpdatedOrderList_Partial()
        {
            try
            {
                List<ViewBalanceOrderWithSumQty> _lstViewBalanceOrderWithSumQty = new List<ViewBalanceOrderWithSumQty>();
                _lstViewBalanceOrderWithSumQty = _icontract.GetUpdatedOrderList().Result;
                 return PartialView("_UpdatedOrderList",_lstViewBalanceOrderWithSumQty);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "GetViewSaleTrend: " + ex.Message });
            }
        }
        public ActionResult ProductionDashboard()
        {
            try
            {
                _oProductionDashboardModel = new ProductionDashboardModel();
                _oProductionDashboardModel = _icontract.GetProductionDashboard().Result;
                return View(_oProductionDashboardModel);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "ProductionDashboard: " + ex.Message });
            }
        }
        public ActionResult GetViewQCTrend()
        {
            try
            {
                List<ProductionDashboard_QCTrendModel> result = new List<ProductionDashboard_QCTrendModel>();
                result = _icontract.GetViewQCTrend().Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "GetViewSaleTrend: " + ex.Message });
            }
        }
        public ActionResult RMInventoryDashboard()
        {
            try
            {
                _oRMStockSummaryModel = new RMStockSummaryModel();
                _oRMStockSummaryModel = _icontract.GetRMInventoryDashboard().Result;
                return View(_oRMStockSummaryModel);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "RMInventoryDashboard: " + ex.Message });
            }
        }
        public ActionResult FGInventoryDashboard()
        {
            try
            {
                _oFinishGoodsDashboardModel = new FinishGoodsDashboardModel();
                _oFinishGoodsDashboardModel = _icontract.GetFGInventoryDashboard().Result;
                return View(_oFinishGoodsDashboardModel);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "FGInventoryDashboard: " + ex.Message });
            }
        }
        public ActionResult SuppliersDashboard()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "SuppliersDashboard: " + ex.Message });
            }
        }
        public ActionResult GetViewProductStockThicknessWise()
        {
            try
            {
                List<ViewProductStockThicknessWise> result = new List<ViewProductStockThicknessWise>();
                result = _icontract.GetViewProductStockThicknessWise().Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "GetViewProductStockThicknessWise: " + ex.Message });
            }
        }
        public ActionResult GetViewProductStockMasterFinishWise()
        {
            try
            {
                List<ViewProductStockMasterFinishWise> result = new List<ViewProductStockMasterFinishWise>();
                result = _icontract.GetViewProductStockMasterFinishWise().Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "GetViewProductStockMasterFinishWise: " + ex.Message });
            }
        }
        public ActionResult GetDashBoardRMMinLevel()
        {
            try
            {
                List<ViewDashBoardRMMinLevel> result = new List<ViewDashBoardRMMinLevel>();
                result = _icontract.GetDashBoardRMMinLevel().Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("GetDashBoardRMMinLevel " + ex.Message);
            }
        }
        public async Task<ActionResult> GetRMMinimumLevelReport_Partial(int consumptionDays)
        {
            try
            {
                //var rmStockConsumptionList = await _icontract.GetRMMinimumLevelReport();
                //return PartialView("_RMMinimumLevelReport", rmStockConsumptionList);
                var data = await _icontract.GetRMMinimumLevelReport(consumptionDays);
                return PartialView("_RMMinimumLevelReport", data);
            }
            catch (Exception ex)
            {
                return Json(new  { success = false,  message = "Error loading RM Minimum Level Report: " + (ex.InnerException?.Message ?? ex.Message) });
            }
        }
        public async Task<ActionResult> GetPRDCatWiseReport_Partial()
        {
            try
            {
                var PRDCatWiseReport = await _icontract.GetPRDCatWiseReport();
                return PartialView("_PRDCatWiseReport", PRDCatWiseReport);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error loading " + (ex.InnerException?.Message ?? ex.Message) });
            }
        }
        //public async Task<ActionResult> GetBelowAvgDispatchReport_Partial()
        //{
        //    try
        //    {
        //        var BelowAvgDispatchReport = await _icontract.GetBelowAvgDispatchReport();
        //        return PartialView("_BelowAvgDispatchReport", BelowAvgDispatchReport);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = "Error loading " + (ex.InnerException?.Message ?? ex.Message) });
        //    }
        //}
        public ActionResult GetBelowAvgDispatchReport_Partial(int dispatchDays, int stockDays)
        {
            try
            {
                var result = _icontract.GetBelowAvgDispatchReport(dispatchDays, stockDays).Result;
                return PartialView("_BelowAvgDispatchReport", result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "GetBelowAvgDispatchReport_Partial: " + ex.Message });
            }
        }

        public ActionResult GetViewPRDCatWise()
        {
            try
            {
                var result =  _icontract.GetPRDCatWiseReport();
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "GetViewPRDCatWise: " + ex.Message });
            }
        }
        public ActionResult GetViewProductStockChart()
        {
            try
            {
                List<ViewProductStockCatWise> result = new List<ViewProductStockCatWise>();
                result = _icontract.GetViewProductStockChart().Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "GetViewSaleTrend: " + ex.Message });
            }
        }
        public ActionResult GetViewCatWiseChart()
        {
            try
            {
                List<CategoryWiseQCSummaryForPRDDashBoard> result = new List<CategoryWiseQCSummaryForPRDDashBoard>();
                result = _icontract.GetViewCatWiseChart().Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "GetViewSaleTrend: " + ex.Message });
            }
        }


        public async Task<ActionResult> GetProductCateStockWiseReport_Partial()
        {
            try
            {
                var ProductCateStock = await _icontract.GetProductCateStockWiseReport();
                return PartialView("_ProductCateStockWiseReport", ProductCateStock);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error loading " + (ex.InnerException?.Message ?? ex.Message) });
            }
        }
        public async Task<ActionResult> GetRMMinimumLevelManualReport_Partial(int consumptionDays)
        {
            try
            {
                //var rmStockConsumptionList = await _icontract.GetRMMinimumLevelReport();
                //return PartialView("_RMMinimumLevelReport", rmStockConsumptionList);
                var data = await _icontract.GetRMMinimumLevelManualReport_Partial();
                return PartialView("_RMReorderLevelReport", data);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error loading RM Minimum Level Report: " + (ex.InnerException?.Message ?? ex.Message) });
            }
        }

    }
}
