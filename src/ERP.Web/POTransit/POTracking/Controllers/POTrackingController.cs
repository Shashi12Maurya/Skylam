using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Http;
using ERP.Business.Contracts.POTransit;
using ERP.Web.POTransit.POTracking.Models;
using ERP.Business;
using ERP.Web.Areas.Packing.Models;

namespace ERP.Web.Areas.POTracking.Controllers
{
    [AuthLogin]
    [Area("POTracking")]
    public class POTrackingController : Controller
    {
        TblPOTracking _TblPOTracking = new TblPOTracking();
        IHostingEnvironment _env;
        IPOTrackingContract _iPOTracking;
        POTrackingModel _oPOTrackingModel;
        public POTrackingController(IHostingEnvironment env, IPOTrackingContract so)
        {
            _env = env;
            _iPOTracking = so;
        }
        public ActionResult POTracking()
        {
            try
            {
                 _oPOTrackingModel = new POTrackingModel();
                _oPOTrackingModel.SupplierList = Helper.ConvertObjectToSelectList(_iPOTracking.GetSupplierList().Result);
                _oPOTrackingModel.POList = Helper.FillDropDownList_Empty();
                _oPOTrackingModel.POTransitTagList = Helper.FillDropDownList_Empty();
                _oPOTrackingModel.POTrackingDate = DateTime.Now.Date;
                return View(_oPOTrackingModel);
            }
            catch (Exception ex)
            {
                return Json("POTracking " + ex.Message);
            }
        }
        public JsonResult GetPONoList(int id)
        {
            try
            {
                return Json(_iPOTracking.GetPONoList(id).Result);
            }
            catch (Exception ex)
            {
                return Json("GetPONoList " + ex.Message);
            }
        }
        public JsonResult GetPOTransitTagList(int id)
        {
            try
            {
                return Json(_iPOTracking.GetPOTransitTagList(id).Result);
            }
            catch (Exception ex)
            {
                return Json("GetPOTransitTagList " + ex.Message);
            }
        }
        public ActionResult POTrackingList()
        {
            try
            {
                _oPOTrackingModel = new POTrackingModel();
                _oPOTrackingModel.SupplierList = Helper.ConvertObjectToSelectList(_iPOTracking.GetSupplierList().Result);
                _oPOTrackingModel.POList = Helper.ConvertObjectToSelectList(_iPOTracking.GetPONoList(0).Result);
                _oPOTrackingModel.POTransitTagList = Helper.ConvertObjectToSelectList(_iPOTracking.GetPOTransitTagList(0).Result);
                _oPOTrackingModel.DateFrom = DateTime.Now.Date;
                _oPOTrackingModel.DateTo = DateTime.Now.Date;
                return View(_oPOTrackingModel);
            }
            catch (Exception ex)
            {
                return Json("POTrackingList " + ex.Message);
            }
        }
        public ActionResult POTrackingList_Partial(POSearch _obj)
        {
            try
            {
                return PartialView("_POTrackingList", _iPOTracking.GetPOTrackingList(_obj).Result);
            }
            catch (Exception ex)
            {
                return Json("POTrackingList_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult POTracking(POTrackingModel obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    TblPOTracking _oTblPOTracking = new TblPOTracking();
                    _oTblPOTracking.POTrackingId = obj.POTrackingId;
                    _oTblPOTracking.SupplierId = obj.SupplierId;
                    _oTblPOTracking.POId = obj.POId;
                    _oTblPOTracking.POTransitTagId = obj.POTransitTagId;
                    _oTblPOTracking.POTrackingDate = obj.POTrackingDate;
                    _oTblPOTracking.Remark = obj.Remark;
                    _oTblPOTracking.SessionYear = Helper.Create_Session();
                    _oTblPOTracking.UserId = HttpContext.Session.GetInt32("userid").Value;
                    _oTblPOTracking.POTrackingDate = obj.POTrackingDate;
                    _oTblPOTracking.EntryDate = DateTime.Now;
                    string result = _iPOTracking.Post(_oTblPOTracking).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(obj);
            }
            catch (Exception ex)
            {
                return Json("CreatePOTracking " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditPOTracking")]
        public IActionResult EditPOTracking(TblPOTracking obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    TblPOTracking _oTblPOTracking = new TblPOTracking();
                    _oTblPOTracking.POTrackingId = obj.POTrackingId;
                    _oTblPOTracking.SupplierId = obj.SupplierId;
                    _oTblPOTracking.POId = obj.POId;
                    _oTblPOTracking.POTransitTagId = obj.POTransitTagId;
                    _oTblPOTracking.POTrackingDate = obj.POTrackingDate;
                    _oTblPOTracking.Remark = obj.Remark;
                    string result = _iPOTracking.Put(obj).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(obj);
            }
            catch (Exception ex)
            {
                return Json("EditPOTracking " + ex.Message);
            }
        }
        public ActionResult EditPOTracking(int id)
        {
            try
            {
                POTrackingModel _oPOTrackingModel = new POTrackingModel();

                TblPOTracking _TblPOTracking = new TblPOTracking();

                _TblPOTracking = _iPOTracking.Get(id).Result;

                _oPOTrackingModel.SupplierList = Helper.ConvertObjectToSelectList(_iPOTracking.GetSupplierList().Result);
                _oPOTrackingModel.SupplierId = _TblPOTracking.SupplierId;
                _oPOTrackingModel.POList = Helper.ConvertObjectToSelectList(_iPOTracking.GetPONoList(_TblPOTracking.SupplierId).Result);
                _oPOTrackingModel.POTransitTagList = Helper.ConvertObjectToSelectList(_iPOTracking.GetPOTransitTagListForEdit(_TblPOTracking.POId, _TblPOTracking.POTransitTagId).Result);
                _oPOTrackingModel.POId = _TblPOTracking.POId;
                _oPOTrackingModel.POTransitTagId = _TblPOTracking.POTransitTagId;
                _oPOTrackingModel.POTrackingDate = _TblPOTracking.POTrackingDate;
                _oPOTrackingModel.POTrackingId = _TblPOTracking.POTrackingId;
                _oPOTrackingModel.Remark = _TblPOTracking.Remark;
                return View("POTracking", _oPOTrackingModel);
            }
            catch (Exception ex)
            {
                return Json("EditPOTracking " + ex.Message);
            }
        }
        public ActionResult DeletePOTracking(int id)
        {
            try
            {
                APIPostResponse aPIPostResponse = new APIPostResponse();
                aPIPostResponse = _iPOTracking.Delete(id).Result;
                return Json(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("DeletePOTracking " + ex.Message);
            }
        }
        public ActionResult POTracker()
        {
            try
            {
                _oPOTrackingModel = new POTrackingModel();
                _oPOTrackingModel.POList = Helper.ConvertObjectToSelectList(_iPOTracking.GetPONoList(0).Result);

                return View(_oPOTrackingModel);
            }
            catch (Exception ex)
            {
                return Json("POTracker " + ex.Message);
            }
        }
        public ActionResult POTrackerList_Partial(POSearch _obj)
        {
            try
            {
                return PartialView("_POTracker", _iPOTracking.GetPOTrackingList(_obj).Result);
            }
            catch (Exception ex)
            {
                return Json("POTrackerList_Partial " + ex.Message);
            }
        }
    }
}

