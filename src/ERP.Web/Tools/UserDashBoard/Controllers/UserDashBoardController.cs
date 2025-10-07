using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.UserDashBoard.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Web.Areas.UserDashBoard.Controllers
{
    [AuthLogin]
    [Area("UserDashBoard")]
    public class UserDashBoardController : Controller
    {
        TblUserDashBoard _oUserDashBoard = new TblUserDashBoard();
        UserDashBoardModel _oUserDashBoardModel = new UserDashBoardModel();
        IHostingEnvironment _env;
        IUserDashBoardContract _iUserDashBoard;

        public UserDashBoardController(IHostingEnvironment env, IUserDashBoardContract un)
        {
            _env = env;
            _iUserDashBoard = un;
        }

        public ActionResult CreateUserDashBoard()
        {
            try
            {
                _oUserDashBoardModel = new UserDashBoardModel();
                _oUserDashBoardModel.UserList = Helper.ConvertObjectToSelectList(_iUserDashBoard.GetUserList().Result);
                List<TblDashBoardPoint> _lstTblUserDashBoard = _iUserDashBoard.GetUserDashBoardList().Result;
                List<UserDashBoardRightModel> _lstUserDashBoardRightModel = new List<UserDashBoardRightModel>();
                UserDashBoardRightModel _oUserDashBoardRightModel;
                for (var i = 0; i < _lstTblUserDashBoard.Count; i++)
                {
                    _oUserDashBoardRightModel = new UserDashBoardRightModel();
                    _oUserDashBoardRightModel.DashBoardPointId = _lstTblUserDashBoard[i].DashBoardPointId;
                    _oUserDashBoardRightModel.DashBoardPoint = _lstTblUserDashBoard[i].DashBoardPoint;
                    _oUserDashBoardRightModel.Selected = false;
                    lock (_lstUserDashBoardRightModel)
                    {
                        _lstUserDashBoardRightModel.Add(_oUserDashBoardRightModel);
                    }
                }
                _oUserDashBoardModel.UserDashBoardRightModel = _lstUserDashBoardRightModel;
                return View(_oUserDashBoardModel);
            }
            catch (Exception ex)
            {
                return Json("CreateUserDashBoard " + ex.Message);
            }
        }
        [HttpPost]
        public IActionResult CreateUserDashBoard(UserDashBoardModel _oUserDashBoardModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    List<TblUserDashBoard> _lstUserDashBoard = new List<TblUserDashBoard>();
                    if (_oUserDashBoardModel.UserDashBoardRightModel != null)
                    {
                        TblUserDashBoard _oTblUserDashboardDashBoard;
                        for (int i = 0; i < _oUserDashBoardModel.UserDashBoardRightModel.Count; i++)
                        {
                            if (_oUserDashBoardModel.UserDashBoardRightModel[i].Selected == true)
                            {
                                _oTblUserDashboardDashBoard = new TblUserDashBoard();
                                _oTblUserDashboardDashBoard.UserDashBoardId = 0;
                                _oTblUserDashboardDashBoard.DashBoardPointId = _oUserDashBoardModel.UserDashBoardRightModel[i].DashBoardPointId;
                                _oTblUserDashboardDashBoard.UserId = _oUserDashBoardModel.UserId;
                                lock (_lstUserDashBoard)
                                {
                                    _lstUserDashBoard.Add(_oTblUserDashboardDashBoard);
                                }
                            }
                        }
                        string result = _iUserDashBoard.Post(_lstUserDashBoard).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(_oUserDashBoardModel);
            }
            catch (Exception ex)
            {
                return Json("CreateUser " + ex.Message);
            }
        }
        public ActionResult ShowAssignedDashBoard(int userid)
        {
            try
            {
                _oUserDashBoardModel = new UserDashBoardModel();

                List<ViewUserDashBoard> _lstViewUserDashboardDashBoard = _iUserDashBoard.GetUserAssignedDashBoardList(userid).Result;
                List<UserDashBoardRightModel> _lstUserDashBoardRightModel = new List<UserDashBoardRightModel>();
                UserDashBoardRightModel _oUserDashBoardRightModel;
                for (var i = 0; i < _lstViewUserDashboardDashBoard.Count; i++)
                {
                    _oUserDashBoardRightModel = new UserDashBoardRightModel();
                    _oUserDashBoardRightModel.DashBoardPointId = _lstViewUserDashboardDashBoard[i].DashBoardPointId;
                    _oUserDashBoardRightModel.DashBoardPoint = _lstViewUserDashboardDashBoard[i].DashBoardPoint;
                    _oUserDashBoardRightModel.Selected = false;
                    lock (_lstUserDashBoardRightModel)
                    {
                        _lstUserDashBoardRightModel.Add(_oUserDashBoardRightModel);
                    }
                }
                _oUserDashBoardModel.UserDashBoardRightModel = _lstUserDashBoardRightModel;
                return PartialView("_ShowAssignedDashBoardList", _oUserDashBoardModel);
            }
            catch (Exception ex)
            {
                return Json("ShowAssignedMenu " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult RemoveUserAssignedDashBoard([FromBody] List<UserDashBoardModel> _oUserDashBoardModel)
        {
            string result = "";
            try
            {
                List<TblUserDashBoard> _listTblUserDashboardDashBoard = new List<TblUserDashBoard>();
                TblUserDashBoard _oTblUserDashboardDashBoard;
                for (int i = 0; i < _oUserDashBoardModel.Count; i++)
                {
                    _oTblUserDashboardDashBoard = new TblUserDashBoard();
                    _oTblUserDashboardDashBoard.UserId = _oUserDashBoardModel[i].UserId;
                    _oTblUserDashboardDashBoard.DashBoardPointId = _oUserDashBoardModel[i].DashBoardPointId;
                    lock (_listTblUserDashboardDashBoard)
                    {
                        _listTblUserDashboardDashBoard.Add(_oTblUserDashboardDashBoard);
                    }
                }
                result = _iUserDashBoard.RemoveUserAssignedDashBoard(_listTblUserDashboardDashBoard).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("RemoveUserAssignedDashBoard " + ex.Message);
            }
        }
        public ActionResult UserDashBoard_Partial(int userid)
        {
            try
            {
                List<ViewUserDashBoard> _lstViewUserDashboardDashBoard = _iUserDashBoard.GetUserAssignedDashBoardList(userid).Result;
                return PartialView("_UserDashBoardList", _lstViewUserDashboardDashBoard);
            }
            catch (Exception ex)
            {
                return Json("ShowAssignedMenu " + ex.Message);
            }
        }
      
        public ActionResult GetDashBoardUpcomingOrder()
        {
            try
            {
                List<ViewOrderStatus> result = new List<ViewOrderStatus>();
                result = _iUserDashBoard.GetDashBoardUpcomingOrder().Result;
                return PartialView("_UpcomingOrder", result);
            }
            catch (Exception ex)
            {
                return Json("GetDashBoardRMMinLevel " + ex.Message);
            }
        }
        public ActionResult GetDashBoardUpcomingPO()
        {
            try
            {
                List<ViewPOBalance> result = new List<ViewPOBalance>();
                result = _iUserDashBoard.GetDashBoardUpcomingPO().Result;
                return PartialView("_UpcomingPO", result);
            }
            catch (Exception ex)
            {
                return Json("GetDashBoardUpcomingPO " + ex.Message);
            }
        }

        public IActionResult DashBoard(int id)
        {
            try
            {
                _oUserDashBoardModel = new UserDashBoardModel();
                _oUserDashBoardModel.WithOutlogin = id;
                int userid = HttpContext.Session.GetInt32("userid").Value;
                List<ViewUserDashBoard> _lstViewUserDashboardDashBoard = _iUserDashBoard.GetUserAssignedDashBoardList(userid).Result;
                _oUserDashBoardModel.ViewUserDashBoard= _lstViewUserDashboardDashBoard;
                return View(_oUserDashBoardModel);
            }
            catch (Exception ex)
            {
                return Json("Index " + ex.Message);
            }
        }

        public ActionResult GetDashBoardRMMinLevel()
        {
            try
            {
                List<ViewDashBoardRMMinLevel> result = new List<ViewDashBoardRMMinLevel>();
                result = _iUserDashBoard.GetDashBoardRMMinLevel().Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("GetDashBoardRMMinLevel " + ex.Message);
            }
        }


        public ActionResult GetDashBoardDelayedOrder()
        {
            try
            {
                List<ViewDashBoardDelayedOrder> result = new List<ViewDashBoardDelayedOrder>();
                result = _iUserDashBoard.GetDashBoardDelayedOrder().Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("GetDashBoardDelayedOrder " + ex.Message);
            }
        }

        public ActionResult GetDashBoardTodayDispatchSummary()
        {
            try
            {
                //List<ViewTodayDispatchSummary> result = new List<ViewTodayDispatchSummary>();
                //result = _iUserDashBoard.GetDashBoardTodayDispatchSummary().Result;
                //return PartialView("_TodayDispatchSummary", result);
                List<ViewTodayDispatchSummary> result = new List<ViewTodayDispatchSummary>();
                result = _iUserDashBoard.GetDashBoardTodayDispatchSummary().Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "GetDashBoardTodayDispatchSummary: " + ex.Message });
            }
        }

        public ActionResult GetDashBoardMinMaxLevelReport()
        {
            try
            {
                List<ViewProductStock> result = new List<ViewProductStock>();
                result = _iUserDashBoard.GetDashBoardMinMaxLevelReport().Result;
                return PartialView("_MinMaxLevelReport", result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "GetDashBoardMinMaxLevelReport:" + ex.Message });
            }
        }

        public ActionResult GetViewProductStockMasterFinishWise()
        {
            try
            {
                List<ViewProductStockMasterFinishWise> result = new List<ViewProductStockMasterFinishWise>();
                result = _iUserDashBoard.GetViewProductStockMasterFinishWise().Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "GetViewProductStockMasterFinishWise: " + ex.Message });
            }
        }
        public ActionResult GetViewProductStockThicknessWise()
        {
            try
            {
                List<ViewProductStockThicknessWise> result = new List<ViewProductStockThicknessWise>();
                result = _iUserDashBoard.GetViewProductStockThicknessWise().Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "GetViewProductStockThicknessWise: " + ex.Message });
            }
        }

        public ActionResult GetViewProductStockCatWise()
        {
            try
            {
                List<ViewProductStockCatWise> result = new List<ViewProductStockCatWise>();
                result = _iUserDashBoard.GetViewProductStockCatWise().Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "GetViewProductStockCatWise: " + ex.Message });
            }
        }

        public ActionResult GetViewScanTrend()
        {
            try
            {
                List<ViewScanTrend> result = new List<ViewScanTrend>();
                result = _iUserDashBoard.GetViewScanTrend().Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "GetViewScanTrend: " + ex.Message });
            }
        }

        public ActionResult GetViewOngoingPacking()
        {
            try
            {
                List<ViewOngoingPacking> result = new List<ViewOngoingPacking>();
                result = _iUserDashBoard.GetViewOngoingPacking().Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "GetViewOngoingPacking: " + ex.Message });
            }
        }
        public ActionResult GetViewSaleTrend()
        {
            try
            {
                List<ViewSaleTrend> result = new List<ViewSaleTrend>();
                result = _iUserDashBoard.GetViewSaleTrend().Result;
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
                result = _iUserDashBoard.GetViewSaleMonthWise().Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "GetViewSaleTrend: " + ex.Message });
            }
        }

        
    }
}
