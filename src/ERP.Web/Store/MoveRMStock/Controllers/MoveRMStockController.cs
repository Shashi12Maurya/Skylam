using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.MoveRMStock.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace ERP.Web.Areas.MoveRMStock.Controllers
{
    [AuthLogin]
    [Area("MoveRMStock")]
    public class MoveRMStockController : Controller
    {
        MoveRMStockModel _moveRMStockmodel = new MoveRMStockModel();
        IHostingEnvironment _env;
        IMoveRMStockContract _imovermstock;

        public MoveRMStockController(IHostingEnvironment env, IMoveRMStockContract mrs)
        {
            _env = env;
            _imovermstock = mrs;
        }

        public ActionResult MoveRMStockList()
        {
            try
            {
                _moveRMStockmodel = new MoveRMStockModel();
                _moveRMStockmodel.RMCategoryList = Helper.ConvertObjectToSelectList(_imovermstock.GetRMCategoryList().Result);
                _moveRMStockmodel.RMSubCategoryList = Helper.FillDropDownList_Empty();

                //_moveRMStockmodel.ContractorList = Helper.ConvertObjectToSelectList(_iissue.GetContractorList().Result);
                _moveRMStockmodel.SupplierList = Helper.ConvertObjectToSelectList(_imovermstock.GetSupplierList().Result);

                _moveRMStockmodel.DateFrom = DateTime.Now.Date;
                _moveRMStockmodel.DateTo = DateTime.Now.Date;
                _moveRMStockmodel.SessionList = Helper.ConvertObjectToSelectList_WithText(_imovermstock.GetSessionYearList().Result);
                _moveRMStockmodel.MonthList = Helper.ConvertObjectToSelectList(_imovermstock.GetMonthList().Result);
                _moveRMStockmodel.YearList = Helper.ConvertObjectToSelectList_WithText(_imovermstock.GetYearList().Result);
                return View(_moveRMStockmodel);
            }
            catch (Exception ex)
            {
                return Json("MoveRMStockList " + ex.Message);
            }
        }

        public ActionResult MoveRMStockList_Partial(StoreSearch obj)
        {
            try
            {
                var data = _imovermstock.GetViewMoveRMStock(obj).Result;
                return PartialView("_MoveRMStockList", data);
            }
            catch (Exception ex)
            {
                return Json("MoveRMStockList_Partial " + ex.Message);
            }
        }

        public JsonResult GetRMSubCategoryList(long rmcatid)
        {
            try
            {
                return Json(_imovermstock.GetRMSubCategoryList(rmcatid).Result);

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
                return Json(_imovermstock.GetRMList(rmscatid).Result);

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
                return Json(_imovermstock.GetSupplierList(ritemid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetSupplierList " + ex.Message);
            }
        }

        public JsonResult GetStoreRackList(long storeid)
        {
            try
            {
                return Json(_imovermstock.GetStoreRackList(storeid).Result);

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
                return Json(_imovermstock.GetRItemShow(ritemid).Result);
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
                return Json(_imovermstock.GetRackNoList(suppid, rmid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetRackNoList " + ex.Message);
            }
        }

        public ActionResult CreateMoveRMStock()
        {
            try
            {
                _moveRMStockmodel = new MoveRMStockModel();
                _moveRMStockmodel.RMList = Helper.ConvertObjectToSelectList(_imovermstock.GetRMList().Result);
                _moveRMStockmodel.SupplierList = Helper.FillDropDownList_Empty();
                _moveRMStockmodel.RackNoList = Helper.FillDropDownList_Empty();
                _moveRMStockmodel.LotNoList = Helper.FillDropDownList_Empty();
                return View(_moveRMStockmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateMoveRMStock " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateMoveRMStock([FromBody] MoveRMStockModel RMStockM)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    // duplicate = _imovermstock.CheckDuplicate(RMStockM.RitemID, RMStockM.SupplierID, RMStockM.RackID).Result;
                    if (duplicate == 0)
                    {
                        Move_RMStock _moverm = new Move_RMStock();
                        _moverm.MoveRMStockID = _imovermstock.GetNewMoveRMStockID().Result;
                        _moverm.RitemID_From = RMStockM.RitemID_From;
                        _moverm.SupplierID_From = RMStockM.SupplierID_From;
                        _moverm.RackID_From = RMStockM.RackID_From;
                        _moverm.RitemID_To = RMStockM.RitemID_To;
                        _moverm.SupplierID_To = RMStockM.SupplierID_To;
                        _moverm.RackID_To = RMStockM.RackID_To;
                        _moverm.Quantity = RMStockM.Quantity;
                        _moverm.Remark = RMStockM.Remark;

                        _moverm.EntryDate = DateTime.Now.Date;
                        _moverm.SessionYear = Helper.Create_Session();
                        _moverm.UserId = HttpContext.Session.GetInt32("userid").Value;
                        _moverm.LotNo = RMStockM.LotNo;
                        if (RMStockM.RackID_From != RMStockM.RackID_To)
                        {
                            string result = _imovermstock.Post(_moverm).Result;
                            ModelState.Clear();
                            return Json(result);
                        }
                        else
                        {
                            return BadRequest("1");
                        }
                    }
                    else
                    {
                        object err = "1";
                        return BadRequest(err);
                    }
                }
                return View(RMStockM);
            }
            catch (Exception ex)
            {
                return Json("CreateMoveRMStock " + ex.Message);
            }
        }

        public ActionResult DeleteMoveRMStock(int movermstockId)
        {
            try
            {
                _imovermstock.Delete(movermstockId);
                return Ok();
            }
            catch (Exception ex)
            {
                return Json("DeleteMoveRMStock " + ex.Message);
            }
        }

        public JsonResult GetRMRackStock(long ritemid, long suppid, long rackid, string lotno)
        {
            try
            {
                return Json(_imovermstock.GetRMRackStock(ritemid, suppid, rackid, lotno).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMRackStock " + ex.Message);
            }
        }

        public JsonResult GetBatch_LotNoFromRM_Supp_Rack(long ritemid, long suppid, long rackid)
        {
            try
            {
                return Json(_imovermstock.GetBatch_LotNoFromRM_Supp_Rack(ritemid, suppid, rackid).Result);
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
        //        return Json(_imovermstock.GetRMRackStockFromBatchLotNo(rowidlotid).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetRMRackStockFromBatchLotNo " + ex.Message);
        //    }
        //}


        public ActionResult RawmaterialRackStock_Partial(long ritemid)
        {
            try
            {
                List<ViewRMStockRackWise> _vRmStockRackWise = new List<ViewRMStockRackWise>();
                _vRmStockRackWise = _imovermstock.GetViewRawMateriaStockRackWise(ritemid).Result;
                List<MoveRMRackStockModel> listmovermrackstock = new List<MoveRMRackStockModel>();
                MoveRMRackStockModel _movermrackstock;

                for (int i = 0; i < _vRmStockRackWise.Count; i++)
                {
                    _movermrackstock = new MoveRMRackStockModel();
                    _movermrackstock.RItemID = _vRmStockRackWise[i].RItem_Id;
                    _movermrackstock.SupplierId = _vRmStockRackWise[i].SupplierId;
                    _movermrackstock.SupplierName = _vRmStockRackWise[i].SupplierName;
                    _movermrackstock.LotNo = _vRmStockRackWise[i].LotNo;
                    _movermrackstock.RackId = _vRmStockRackWise[i].RackId;
                    _movermrackstock.RackNo = _vRmStockRackWise[i].RackNo;
                    _movermrackstock.CurrentStock = _vRmStockRackWise[i].CurrentStock;
                    _movermrackstock.Rate = _vRmStockRackWise[i].Rate;
                    _movermrackstock.CostUnitSName = _vRmStockRackWise[i].CostUnitSName;
                    _movermrackstock.StoreId = _vRmStockRackWise[i].StoreId;
                    _movermrackstock.StoreName = _vRmStockRackWise[i].StoreName;
                    _movermrackstock.BranchId = _vRmStockRackWise[i].BranchId;
                    _movermrackstock.BranchCode = _vRmStockRackWise[i].BranchCode;
                    lock (listmovermrackstock)
                    {
                        listmovermrackstock.Add(_movermrackstock);
                    }
                }

                MoveRMStockModel _moveRMStockmodel = new MoveRMStockModel();
                _moveRMStockmodel.RackNoList = Helper.ConvertObjectToSelectList(_imovermstock.GetRackNoListWithBranchStore().Result);
                _moveRMStockmodel.MoveRMRackStockModel = listmovermrackstock;
                return View("_MoveRMRackStock", _moveRMStockmodel);
            }
            catch (Exception ex)
            {
                return Json("RMRackStock_Partial " + ex.Message);
            }
        }
    }
}
