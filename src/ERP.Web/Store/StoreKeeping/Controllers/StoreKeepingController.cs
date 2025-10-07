using CrystalDecisions.CrystalReports.Engine;
using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.StoreKeeping.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Web.Areas.StoreKeeping.Controllers
{
    [AuthLogin]
    [Area("StoreKeeping")]
    public class StoreKeepingController : Controller
    {
        StoreKeepingModel SKM = new StoreKeepingModel();
        IHostingEnvironment _env;
        IStoreKeepingContract _isk;

        public StoreKeepingController(IHostingEnvironment env, IStoreKeepingContract sk)
        {
            _env = env;
            _isk = sk;
        }

        public ActionResult List()
        {

            try
            {
                SKM = new StoreKeepingModel();
                SKM.SessionList = Helper.ConvertObjectToSelectList_WithText(_isk.GetSessionYearList().Result);
                SKM.SupplierList = Helper.ConvertObjectToSelectList(_isk.GetSupplierList().Result);
                SKM.MonthList = Helper.ConvertObjectToSelectList(_isk.GetMonthList().Result);
                SKM.YearList = Helper.ConvertObjectToSelectList_WithText(_isk.GetYearList().Result);

                SKM.StoreList = Helper.ConvertObjectToSelectList(_isk.GetStoreList().Result);
                SKM.RackNoList = Helper.ConvertObjectToSelectList(_isk.GetRackList().Result);
                SKM.UserList = Helper.ConvertObjectToSelectList(_isk.GetUser().Result);
                SKM.DateFrom = DateTime.Now.Date;
                SKM.DateTo = DateTime.Now.Date;
                SKM.RMList = Helper.ConvertObjectToSelectList_WithText(_isk.GetRMList().Result);

                SKM.RMCategoryList = Helper.ConvertObjectToSelectList(_isk.GetRMCategoryList().Result);
                SKM.RMSubCategoryList = Helper.FillDropDownList_Empty();
                return View(SKM);
            }
            catch (Exception ex)
            {
                return Json("List " + ex.Message);
            }
        }
        public JsonResult GetRMSubCategoryList(long rmcatid)
        {
            try
            {
                return Json(_isk.GetRMSubCategoryList(rmcatid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMSubCategoryList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadData(StoreSearch _Obj)
        {
            try 
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _isk.LoadStore(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("List" + ex.Message);
            }
        }
        //public ActionResult List_Partial(StoreSearch obj)
        //{
        //    try
        //    {
        //        var data = _isk.GetStoreKeepingList(obj).Result;
        //        return PartialView("_List", data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("List_Partial " + ex.Message);
        //    }
        //}

        public JsonResult GetViewGRNMaster(long grnid)
        {

            try
            {
                ViewGRNMaster _oViewGRNMaster = new ViewGRNMaster();
                _oViewGRNMaster = _isk.GetViewGRNMaster(grnid).Result;
                return Json(_oViewGRNMaster);
            }
            catch (Exception ex)
            {
                return Json("GetViewGRNMaster " + ex.Message);
            }
        }

        public JsonResult GetStoreRackList(long storeid)
        {

            try
            {
                return Json(_isk.GetStoreRackList(storeid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetRackNoList " + ex.Message);
            }
        }

        public JsonResult GetRackNoList(long suppid, long rmid)
        {

            try
            {
                return Json(_isk.GetRackNoList(suppid, rmid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetRackNoList " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult CreateStoreKeeping()
        {

            try
            {
                SKM = new StoreKeepingModel();
                // SKM.GRNNoList = Helper.ConvertObjectToSelectList(_isk.GetGRNList().Result);
                SKM.StoreList = Helper.ConvertObjectToSelectList(_isk.GetStoreList().Result);
                SKM.RackNoList = Helper.FillDropDownList_Empty();
                SKM.StoreKeepingDate = DateTime.Now.Date;
                StoreKeepingMaster _oStoreKeepingMaster = new StoreKeepingMaster();
                _oStoreKeepingMaster.StoreKeepingDate = DateTime.Now.Date;
                _oStoreKeepingMaster = _isk.GetStoreKeepingNO_Session(_oStoreKeepingMaster).Result;

                SKM.StoreKeepingNO = _oStoreKeepingMaster.StoreKeepingNO;
                SKM.GRNNoList = Helper.ConvertObjectToSelectList(_isk.GetGRNListAgaistDate(_oStoreKeepingMaster).Result);
                // SKM.StoreKeepingNO = _isk.GetNewStoreKeepingNO().Result;
                SKM.EditMode = 0;
                return View(SKM);
            }
            catch (Exception ex)
            {
                return Json("CreateStoreKeeping " + ex.Message);
            }
        }

        public ActionResult CreateStoreKeeping_Partial(long id)
        {

            try
            {
                SKM = new StoreKeepingModel();
                long StoreKeepingId = Convert.ToInt64(_isk.GetStoreKeepingId(id).Result);
                SKM.StoreList = Helper.ConvertObjectToSelectList(_isk.GetStoreList().Result);
                SKM.RackNoList = Helper.ConvertObjectToSelectList(_isk.GetRackList().Result);

                List<ViewStoreKeeping> _lstViewStoreKeeping;
                List<ViewGRNForStoreKeeping> _lstViewGRNForStoreKeeping;
                List<StoreKeepingChildModel> _lstStoreKeepingChildModel = new List<StoreKeepingChildModel>();
                StoreKeepingChildModel _oStoreKeepingChildModel;
                if (StoreKeepingId > 0)
                {
                    SKM.StoreKeepingID = StoreKeepingId;
                    SKM.EditMode = 1;

                    _lstViewStoreKeeping = _isk.GetViewStoreKeeping(StoreKeepingId).Result;
                    SKM.StoreKeepingBY = _lstViewStoreKeeping.FirstOrDefault().StoreKeepingBY;
                    SKM.Remark = _lstViewStoreKeeping.FirstOrDefault().Remark;
                    foreach (var record in _lstViewStoreKeeping)
                    {

                        _oStoreKeepingChildModel = new StoreKeepingChildModel();
                        _oStoreKeepingChildModel.GRNChildID = record.GRNChildID;
                        _oStoreKeepingChildModel.RitemID = record.RItem_Id;
                        _oStoreKeepingChildModel.PONO = record.PONO;
                        _oStoreKeepingChildModel.Code = record.Code;
                        _oStoreKeepingChildModel.Name = record.Name;
                        _oStoreKeepingChildModel.SupplierName = record.SupplierName;
                        _oStoreKeepingChildModel.SupplierCode = record.SupplierCode;
                        _oStoreKeepingChildModel.GRNQty = record.GRNQty;
                        _oStoreKeepingChildModel.CostUnit = record.CostUnit;
                        _oStoreKeepingChildModel.GRNQtySide = record.GRNQtySide;
                        _oStoreKeepingChildModel.LotNo = record.LotNo;
                        _oStoreKeepingChildModel.StoreKeepingQty = record.StoreKeepingQty;
                        _oStoreKeepingChildModel.Side = record.Side;
                        _oStoreKeepingChildModel.RackID = record.RackID;
                        _oStoreKeepingChildModel.StoreId = record.StoreId;
                        _oStoreKeepingChildModel.SupplierID = record.SupplierID;
                        _oStoreKeepingChildModel.RMCategoryId = record.RMCategoryId;
                        _oStoreKeepingChildModel.Rate = record.Rate;
                        _oStoreKeepingChildModel.GRNType = record.GRNType;
                        _oStoreKeepingChildModel.BranchName = record.BranchName;
                        _oStoreKeepingChildModel.StoreKeepingID = record.StoreKeepingID;
                        _oStoreKeepingChildModel.StoreKeepingChildID = record.StoreKeepingChildID;
                        _lstStoreKeepingChildModel.Add(_oStoreKeepingChildModel);
                    }
                }
                else
                {
                    SKM.StoreKeepingID = 0;
                    SKM.EditMode = 0;
                    _lstViewGRNForStoreKeeping = _isk.GetViewGRNForStoreKeeping(id).Result;
                    foreach (var record in _lstViewGRNForStoreKeeping)
                    {

                        _oStoreKeepingChildModel = new StoreKeepingChildModel();
                        _oStoreKeepingChildModel.GRNChildID = record.GRNChildID;
                        _oStoreKeepingChildModel.RitemID = record.RItem_Id;
                        _oStoreKeepingChildModel.PONO = record.PONO;
                        _oStoreKeepingChildModel.Code = record.Code;
                        _oStoreKeepingChildModel.Name = record.Name;
                        _oStoreKeepingChildModel.SupplierName = record.SupplierName;
                        _oStoreKeepingChildModel.SupplierCode = record.SupplierCode;
                        _oStoreKeepingChildModel.GRNQty = record.GRNQty;
                        _oStoreKeepingChildModel.CostUnit = record.CostUnit;
                        _oStoreKeepingChildModel.GRNQtySide = record.GRNQtySide;
                        _oStoreKeepingChildModel.LotNo = record.LotNo;
                        if (record.GRNQtySide == 1)
                        {
                            _oStoreKeepingChildModel.StoreKeepingQty = record.GRNQty;
                        }
                        _oStoreKeepingChildModel.Side = 1;
                        _oStoreKeepingChildModel.RackID = 0;
                        _oStoreKeepingChildModel.StoreId = 0;
                        _oStoreKeepingChildModel.SupplierID = record.SupplierId;
                        _oStoreKeepingChildModel.RMCategoryId = record.RMCategoryId;
                        _oStoreKeepingChildModel.Rate = record.Rate;
                        _oStoreKeepingChildModel.GRNType = record.GRNType;
                        _oStoreKeepingChildModel.BranchName = record.BranchName;
                        _oStoreKeepingChildModel.StoreKeepingID = 0;
                        _oStoreKeepingChildModel.StoreKeepingChildID = 0;
                        _lstStoreKeepingChildModel.Add(_oStoreKeepingChildModel);
                    }
                }

                SKM.StoreKeepingChildModel = _lstStoreKeepingChildModel;
                return View("_CreateStoreKeeping", SKM);
            }
            catch (Exception ex)
            {
                return Json("CreateStoreKeeping_Partial " + ex.Message);
            }
        }


        public ActionResult EditStoreKeeping(long grnid)
        {

            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("EditStoreKeeping " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveStoreKeeping([FromBody] StoreKeepingModel SKM)
        {

            try
            {
                bool status = false;
                StoreKeepingMaster skMaster = new StoreKeepingMaster();
                if (SKM.EditMode == 1)
                {
                    skMaster.StoreKeepingID = SKM.StoreKeepingID;
                    skMaster.StoreKeepingNO = SKM.StoreKeepingNO;
                    skMaster.StoreKeepingSerial = SKM.StoreKeepingSerial;
                }
                else
                {
                    skMaster.StoreKeepingID = 0;//_isk.GetNewStoreKeepingID().Result;
                    skMaster.StoreKeepingNO = "-";// _isk.GetNewStoreKeepingNO().Result;
                    skMaster.StoreKeepingSerial = 0;// _isk.GetNewStoreKeepingSerial().Result;
                }

                skMaster.GRNID = SKM.GRNID;
                skMaster.StoreKeepingDate = SKM.StoreKeepingDate;
                skMaster.StoreKeepingBY = SKM.StoreKeepingBY;
                skMaster.ReadForReserve = SKM.ReadForReserve;
                skMaster.Remark = SKM.Remark;
                skMaster.EntryDate = DateTime.Now.Date;
                skMaster.SessionYear = Helper.Create_Session();
                skMaster.UserID = HttpContext.Session.GetInt32("userid").Value;

                StoreKeepingChild _skchild;
                List<StoreKeepingChild> icollection = new List<StoreKeepingChild>();
                //long SKChildID = _isk.GetNewStoreKeepingChildID().Result;
                int sno = 1;
                for (int i = 0; i < SKM.StoreKeepingChildModel.Count; i++)
                {
                    _skchild = new StoreKeepingChild();
                    _skchild.StoreKeepingChildID = 0;
                    _skchild.StoreKeepingID = skMaster.StoreKeepingID;
                    _skchild.GRNChildID = SKM.StoreKeepingChildModel[i].GRNChildID;
                    _skchild.RitemID = SKM.StoreKeepingChildModel[i].RitemID;
                    _skchild.RackID = SKM.StoreKeepingChildModel[i].RackID;
                    _skchild.StoreKeepingQty = SKM.StoreKeepingChildModel[i].StoreKeepingQty;
                    _skchild.Side = SKM.StoreKeepingChildModel[i].Side;
                    _skchild.SupplierID = SKM.StoreKeepingChildModel[i].SupplierID;
                    _skchild.LotNo = SKM.StoreKeepingChildModel[i].LotNo;
                    _skchild.Rate = SKM.StoreKeepingChildModel[i].Rate;
                    _skchild.RMCategoryId = SKM.StoreKeepingChildModel[i].RMCategoryId;
                    _skchild.SNo = sno;
                    lock (icollection)
                    {
                        icollection.Add(_skchild);
                    }
                    //SKChildID++;
                    sno++;
                }
                skMaster.StoreKeepingChild = icollection;
                APIPostResponse aPIPostResponse = new APIPostResponse();
                if (SKM.EditMode == 1)
                {
                    aPIPostResponse = _isk.Put(skMaster).Result;
                }
                else
                {
                    aPIPostResponse = _isk.Post(skMaster).Result;
                    //string result1 = _isk.PutStoreKeepingStatus(skMaster.GRNID).Result;
                }

                return Json(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("SaveStoreKeeping " + ex.Message);
            }
        }



        [HttpGet]
        public ActionResult RTSGRN()
        {

            try
            {
                SKM = new StoreKeepingModel();
                // SKM.GRNNoList = Helper.ConvertObjectToSelectList(_isk.GetGRNList().Result);
                StoreKeepingMaster _oStoreKeepingMaster = new StoreKeepingMaster();
                _oStoreKeepingMaster.StoreKeepingDate = DateTime.Now.Date;
                SKM.GRNNoList = Helper.ConvertObjectToSelectList(_isk.GetGRNListAgaistDate(_oStoreKeepingMaster).Result);
                SKM.RTSGRNDate = DateTime.Now.Date;
                SKM.RTSGRNNo = _isk.GetNewRTSGRNNo().Result;
                SKM.Remark = "-";
                return View(SKM);
            }
            catch (Exception ex)
            {
                return Json("RTSFromGRN " + ex.Message);
            }
        }

        public ActionResult RTSGRN_Partial(long id)
        {

            try
            {
                List<ViewGRNForStoreKeeping> _listViewGRNForStoreKeeping = new List<ViewGRNForStoreKeeping>();
                _listViewGRNForStoreKeeping = _isk.GetViewGRNForStoreKeeping(id).Result;
                return View("_RTSGRN", _listViewGRNForStoreKeeping);

                //List<RTSFromGRNModel> _listRTSFromGRNModel = new List<RTSFromGRNModel>();
                //RTSFromGRNModel _oRTSFromGRNModel;

                //foreach (ViewGRNForStoreKeeping onerow in _listViewGRNForStoreKeeping)
                //{
                //    _oRTSFromGRNModel = new RTSFromGRNModel();

                //    _oRTSFromGRNModel.GRNChildID = onerow.GRNChildID;
                //    _oRTSFromGRNModel.PONO = onerow.PONO;
                //    _oRTSFromGRNModel.Name = onerow.Name;
                //    _oRTSFromGRNModel.Code = onerow.Code;
                //    _oRTSFromGRNModel.RItem_Id = onerow.RItem_Id;
                //    _oRTSFromGRNModel.LotNo = onerow.LotNo;
                //    _oRTSFromGRNModel.GRNQty = onerow.GRNQty;
                //    _oRTSFromGRNModel.GRNQtySuppUnit = onerow.GRNQtySuppUnit;
                //    _oRTSFromGRNModel.GRNQtySide = onerow.GRNQtySide;
                //    _oRTSFromGRNModel.CostUnit = onerow.CostUnit;
                //    _oRTSFromGRNModel.Unit = onerow.Unit;
                //    _oRTSFromGRNModel.Rate = onerow.Rate;
                //    _oRTSFromGRNModel.HSNCode = onerow.HSNCode;
                //    _oRTSFromGRNModel.TaxId = onerow.TaxId;
                //    _oRTSFromGRNModel.IGSTPer = onerow.IGSTPer;
                //    _oRTSFromGRNModel.CGSTPer = onerow.CGSTPer;
                //    _oRTSFromGRNModel.SGSTPer = onerow.SGSTPer;
                //    _oRTSFromGRNModel.ConversionFactor = onerow.ConversionFactor;
                //    _oRTSFromGRNModel.TaxFullName = onerow.TaxFullName;

                //    _oRTSFromGRNModel.SKQty = onerow.SKQty;
                //    _oRTSFromGRNModel.BalQty = onerow.BalQty;
                //    _oRTSFromGRNModel.BalQtySide = onerow.BalQtySide;

                //    _oRTSFromGRNModel.Amount = 0;
                //    _oRTSFromGRNModel.AmtAfterTax = 0;
                //    _oRTSFromGRNModel.IGSTAmt = 0;
                //    _oRTSFromGRNModel.CGSTAmt = 0;
                //    _oRTSFromGRNModel.SGSTAmt = 0;
                //    _listRTSFromGRNModel.Add(_oRTSFromGRNModel);
                //}
                //return View("_RTSFromGRN", _listRTSFromGRNModel);
            }
            catch (Exception ex)
            {
                return Json("RTSGRN_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveRTSGRN([FromBody] RTSGRNMaster RTSG)
        {

            try
            {
                RTSG.SessionYear = Helper.Create_Sort_Session();
                RTSG.EntryDate = DateTime.Now.Date;
                RTSG.UserID = HttpContext.Session.GetInt32("userid").Value;
                string resp = _isk.PostRTSGRN(RTSG).Result;
                return Json(resp);
            }
            catch (Exception ex)
            {
                return Json("SaveStoreKeeping " + ex.Message);
            }
        }

        public ActionResult RTSGRNList()
        {
            try
            {
                SKM = new StoreKeepingModel();
                SKM.SessionList = Helper.ConvertObjectToSelectList_WithText(_isk.GetShortSessionYearList().Result);
                SKM.SupplierList = Helper.ConvertObjectToSelectList(_isk.GetSupplierList().Result);
                SKM.MonthList = Helper.ConvertObjectToSelectList(_isk.GetMonthList().Result);
                SKM.YearList = Helper.ConvertObjectToSelectList_WithText(_isk.GetYearList().Result);
                SKM.DateFrom = DateTime.Now.Date;
                SKM.DateTo = DateTime.Now.Date;
                return View(SKM);
            }
            catch (Exception ex)
            {
                return Json("List " + ex.Message);
            }
        }

        public ActionResult RTSGRNList_Partial(StoreSearch obj)
        {

            try
            {
                var data = _isk.GetRTSGRNList(obj).Result;
                return PartialView("_RTSGRNList", data);
            }
            catch (Exception ex)
            {
                return Json("RTSGRNList_Partial " + ex.Message);
            }
        }
        public JsonResult GetStoreKeepingNo_Session(DateTime StoreKeepingDate)
        {

            try
            {
                StoreKeepingMaster _oStoreKeepingMaster = new StoreKeepingMaster();
                _oStoreKeepingMaster.StoreKeepingDate = StoreKeepingDate;
                _oStoreKeepingMaster = _isk.GetStoreKeepingNO_Session(_oStoreKeepingMaster).Result;
                return Json(_oStoreKeepingMaster);
            }
            catch (Exception ex)
            {
                return Json("GetGRNNo_Session " + ex.Message);
            }
        }
        public JsonResult GetGRNListAgaistDate(DateTime StoreKeepingDate)
        {
            try
            {
                StoreKeepingMaster _oStoreKeepingMaster = new StoreKeepingMaster();
                _oStoreKeepingMaster.StoreKeepingDate = StoreKeepingDate;
                return Json(_isk.GetGRNListAgaistDate(_oStoreKeepingMaster).Result);
            }
            catch (Exception ex)
            {
                return Json("GetPONoList " + ex.Message);
            }
        }

        public JsonResult Delete(long id)
        {
            try
            {
                return Json(_isk.Delete(id).Result);
            }
            catch (Exception ex)
            {
                return Json("DeleteGRNChid " + ex.Message);
            }
        }
        public JsonResult DeleteRTSGRN(long id)
        {
            try
            {

                return Json(_isk.DeleteRTSGRN(id).Result);
            }
            catch (Exception ex)
            {
                return Json("DeleteGRNChid " + ex.Message);
            }
        }
        public JsonResult DeleteChild(long id)
        {
            try
            {
                var userid = HttpContext.Session.GetInt32("userid").Value;
                return Json(_isk.DeleteChild(id, userid).Result);
            }
            catch (Exception ex)
            {
                return Json("DeleteGRNChid " + ex.Message);
            }
        }
        public JsonResult GetRMList(int rmscatid)
        {
            try
            {
                return Json(_isk.GetRMList(rmscatid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMList " + ex.Message);
            }
        }
    }
}

