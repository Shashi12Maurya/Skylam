using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.AdjustmentRM.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.AdjustmentRM.Controllers
{
    [AuthLogin]
    [Area("AdjustmentRM")]
    public class AdjustmentRMController : Controller
    {
        AdjustmentRMModel _AdjustmentRMmodel = new AdjustmentRMModel();
        IHostingEnvironment _env;
        IAdjustmentRMContract _iadjustmentrm;

        public AdjustmentRMController(IHostingEnvironment env, IAdjustmentRMContract ARMC)
        {
            _env = env;
            _iadjustmentrm = ARMC;
        }

        public ActionResult List()
        {
            try
            {
                _AdjustmentRMmodel = new AdjustmentRMModel();
                _AdjustmentRMmodel.RMCategoryList = Helper.ConvertObjectToSelectList(_iadjustmentrm.GetRMCategoryList().Result);
                _AdjustmentRMmodel.RMSubCategoryList = Helper.FillDropDownList_Empty();

                _AdjustmentRMmodel.RackNoList = Helper.ConvertObjectToSelectList(_iadjustmentrm.GetRackList().Result);
                _AdjustmentRMmodel.RMList = Helper.ConvertObjectToSelectList(_iadjustmentrm.GetRMList().Result);
                _AdjustmentRMmodel.BranchList = Helper.ConvertObjectToSelectList(_iadjustmentrm.GetUserBranchList().Result);
                _AdjustmentRMmodel.SupplierList = Helper.ConvertObjectToSelectList(_iadjustmentrm.GetSupplierList().Result);

                _AdjustmentRMmodel.DateFrom = DateTime.Now.Date;
                _AdjustmentRMmodel.DateTo = DateTime.Now.Date;
                _AdjustmentRMmodel.SessionList = Helper.ConvertObjectToSelectList_WithText(_iadjustmentrm.GetSessionYearList().Result);
                _AdjustmentRMmodel.MonthList = Helper.ConvertObjectToSelectList(_iadjustmentrm.GetMonthList().Result);
                _AdjustmentRMmodel.YearList = Helper.ConvertObjectToSelectList_WithText(_iadjustmentrm.GetYearList().Result);
                _AdjustmentRMmodel.StockTypeList = Helper.FillDropDownList_StockType();
                return View(_AdjustmentRMmodel);
            }
            catch (Exception ex)
            {
                return Json("List " + ex.Message);
            }
        }

        public ActionResult AdjustmentRMList_Partial(StoreSearch obj)
        {
            try
            {
                var data = _iadjustmentrm.GetViewAdjustmentRM(obj).Result;
                return PartialView("_List", data);
            }
            catch (Exception ex)
            {
                return Json("AdjustmentRMList_Partial " + ex.Message);
            }
        }

        public JsonResult GetRMSubCategoryList(long rmcatid)
        {
            try
            {
                return Json(_iadjustmentrm.GetRMSubCategoryList(rmcatid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMSubCategoryList " + ex.Message);
            }
        }

        public JsonResult GetRMList(int rmscatid)
        {
            try
            {
                return Json(_iadjustmentrm.GetRMList(rmscatid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMList " + ex.Message);
            }
        }

        public JsonResult GetSupplierList(long ritemid)
        {
            try
            {
                return Json(_iadjustmentrm.GetSupplierList(ritemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSupplierList " + ex.Message);
            }
        }

        public JsonResult GetRackList()
        {
            try
            {
                return Json(_iadjustmentrm.GetRackList().Result);

            }
            catch (Exception ex)
            {
                return Json("GetRackList " + ex.Message);
            }
        }

        public JsonResult GetRItemShow(long ritemid)
        {
            try
            {
                return Json(_iadjustmentrm.GetRItemShow(ritemid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetRItemShow " + ex.Message);
            }
        }

        public JsonResult GetRackNoList(long suppid, long rmid)
        {
            try
            {
                return Json(_iadjustmentrm.GetRackNoList(suppid, rmid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetRackNoList " + ex.Message);
            }
        }

        public JsonResult GetBatch_LotNoFromRM_Supp_Rack(long ritemid, long suppid, long rackid)
        {
            try
            {
                return Json(_iadjustmentrm.GetBatch_LotNoFromRM_Supp_Rack(ritemid, suppid, rackid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetBatch_LotNoFromRM_Supp_Rack " + ex.Message);
            }
        }

        //public JsonResult GetRMRackStockFromBatchLotNo(long rowidlotid)
        //{
        //    try
        //    {
        //        return Json(_iadjustmentrm.GetRMRackStockFromBatchLotNo(rowidlotid).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetRMRackStockFromBatchLotNo " + ex.Message);
        //    }
        //}

        public ActionResult Create()
        {
            try
            {
                _AdjustmentRMmodel = new AdjustmentRMModel();
                _AdjustmentRMmodel.AdjustmentRMStockID = _iadjustmentrm.GetNewAdjustmentRMID().Result;
                _AdjustmentRMmodel.BranchList = Helper.ConvertObjectToSelectList(_iadjustmentrm.GetUserBranchList().Result);
                _AdjustmentRMmodel.RMList = Helper.ConvertObjectToSelectList(_iadjustmentrm.GetRMList().Result);
                _AdjustmentRMmodel.SupplierList = Helper.FillDropDownList_Empty();
                _AdjustmentRMmodel.RackNoList = Helper.FillDropDownList_Empty();
                _AdjustmentRMmodel.StockTypeList = Helper.FillDropDownList_StockType();
                _AdjustmentRMmodel.LotNoList = Helper.FillDropDownList_Empty();
                _AdjustmentRMmodel.AdjustmentDate = DateTime.Now.Date;
                return View(_AdjustmentRMmodel);
            }
            catch (Exception ex)
            {
                return Json("Create " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult Create(AdjustmentRMModel ARMModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    // duplicate = _imovermstock.CheckDuplicate(RMStockM.RitemID, RMStockM.SupplierID, RMStockM.RackID).Result;
                    if (duplicate == 0)
                    {
                        AdjustmentRMDetails _adujustment = new AdjustmentRMDetails();
                        _adujustment.AdjustmentRMStockID = _iadjustmentrm.GetNewAdjustmentRMID().Result;
                        _adujustment.RitemID = ARMModel.RitemID;
                        _adujustment.SupplierID = ARMModel.SupplierID;
                        _adujustment.RackID = ARMModel.RackID;
                        _adujustment.Quantity = ARMModel.Quantity;
                        _adujustment.StockType = ARMModel.StockType;
                        _adujustment.Remark = ARMModel.Remark;
                        _adujustment.AdjustmentDate = ARMModel.AdjustmentDate;
                        _adujustment.LotNo = ARMModel.LotNo;
                        _adujustment.EntryDate = DateTime.Now;//ARMModel.AdjustmentDate;
                        _adujustment.BranchId = ARMModel.BranchId;
                        _adujustment.SessionYear = Helper.Create_Session();
                        _adujustment.UserID = HttpContext.Session.GetInt32("userid").Value;

                        string result = _iadjustmentrm.Post(_adujustment).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        object err = "1";
                        return BadRequest(err);
                    }
                }
                return View(ARMModel);
            }
            catch (Exception ex)
            {
                return Json("Create " + ex.Message);
            }
        }

        public ActionResult DeleteAdjustmentRM(int adjustmentrmId)
        {
            try
            {
                string result = _iadjustmentrm.Delete(adjustmentrmId).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteAdjustmentRM " + ex.Message);
            }
        }

        public JsonResult GetRMRackStock(long ritemid, long suppid, long rackid, long branchid, string lotno)
        {
            try
            {
                return Json(_iadjustmentrm.GetRMRackStock(ritemid, suppid, rackid, branchid, lotno).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMRackStock " + ex.Message);
            }
        }
       
    }
}
