using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Rack.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Rack.Controllers
{
    [AuthLogin]
    [Area("Rack")]
    public class RackController : Controller
    {
        RackModel _rackmodel = new RackModel();
        IHostingEnvironment _env;
        IRackMasterContract _irack;

        public RackController(IHostingEnvironment env, IRackMasterContract rack)
        {
            _env = env;
            _irack = rack;
        }

        public ActionResult RackList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("RackList " + ex.Message);
            }
        }

        public ActionResult RackList_Partial(string search)
        {
            try
            {
                return PartialView("_RackList", _irack.GetRackMasterList(search).Result);

            }
            catch (Exception ex)
            {
                return Json("RackList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateRack()
        {
            try
            {
                _rackmodel = new RackModel();
                _rackmodel.StoreList = Helper.ConvertObjectToSelectList(_irack.GetStoreList().Result);
                _rackmodel.LineCode = "L";
                return View(_rackmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateRack " + ex.Message);
            }
        }

        public ActionResult EditRack(long id)
        {
            try
            {
                RackMaster _rack = new RackMaster();
                _rack = _irack.Get(id).Result;

                _rackmodel = new RackModel();
                _rackmodel.StoreList = Helper.ConvertObjectToSelectList(_irack.GetStoreList().Result);

                _rackmodel.RackId = _rack.RackId;
                _rackmodel.StoreId = _rack.StoreId;
                _rackmodel.LineCode = _rack.LineCode;
                _rackmodel.LineSNo = _rack.LineSNo;
                _rackmodel.LineNo = _rack.LineNo;
                _rackmodel.RackSNo = _rack.RackSNo;
                _rackmodel.RackNo = _rack.RackNo;
                _rackmodel.Remark = _rack.Remark;
                // _rackmodel.StoreId = _rack.StoreId;
                //_rackmodel.CategoryID = _rack.CategoryID;

                return View(_rackmodel);
            }
            catch (Exception ex)
            {
                return Json("EditRack " + ex.Message);
            }
        }

        //public ActionResult DeleteRack(long rackid)
        //{
        //    try
        //    {
        //        _irack.Delete(rackid);
        //        return RedirectToAction("RackList");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("DeleteRack " + ex.Message);
        //    }
        //}
        public ActionResult DeleteRack(long rackid)
        {
            try
            {
                string res = _irack.Delete(rackid).Result;
                return Json(res);
            }
            catch (Exception ex)
            {
                return Json("DeleteRack " + ex.Message);
            }
        }

        public ActionResult CheckDuplicate(string rackno)
        {
            try
            {
                int check = _irack.CheckDuplicate(rackno).Result;
                return Ok(check);
            }
            catch (Exception ex)
            {
                return Json("CheckDuplicate " + ex.Message);
            }
        }

        //public ActionResult CheckDuplicateEdit(string rackno,long rackid)
        //{
        //    int check = _irack.CheckDuplicateEdit(rackno, rackid).Result;
        //    return Ok(check);
        //}

        [HttpPost]
        public JsonResult CreateRack([FromBody] RackModel rackm)
        {
            try
            {
                RackMaster _rack = new RackMaster();
                _rack.EntryDate = DateTime.Now.Date;
                _rack.SessionYear = Helper.Create_Session();
                _rack.UserId = HttpContext.Session.GetInt32("userid").Value;
                _rack.RackId = _irack.GetNewRackMasterId().Result;
                _rack.StoreId = rackm.StoreId;
                _rack.LineCode = rackm.LineCode;
                _rack.LineSNo = rackm.LineSNo;
                _rack.LineNo = rackm.LineNo;
                _rack.RackSNo = rackm.RackSNo;
                _rack.RackNo = rackm.RackNo;
                _rack.Remark = rackm.Remark;
                // _rack.CategoryID = rackm.CategoryID;
                //_rack.CategorySerialNo = _irack.GetNewCategorySNo(rackm.CategoryID).Result;
                string result = _irack.Post(_rack).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("CreateRack " + ex.Message);
            }
        }

        //[HttpPost, ActionName("EditRack")]
        [HttpPost]
        public JsonResult EditRack([FromBody] RackModel rackm)
        {
            try
            {
                RackMaster _rack = new RackMaster();
                _rack.RackId = rackm.RackId;
                _rack.StoreId = rackm.StoreId;
                _rack.LineCode = rackm.LineCode;
                _rack.LineSNo = rackm.LineSNo;
                _rack.LineNo = rackm.LineNo;
                _rack.StoreId = rackm.StoreId;
                _rack.RackSNo = rackm.RackSNo;
                _rack.RackNo = rackm.RackNo;
                _rack.Remark = rackm.Remark;
                string result = _irack.Put(_rack).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("EditRack " + ex.Message);
            }
        }

        public JsonResult RefreshStoreName()
        {
            try
            {
                return Json(_irack.GetStoreList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshTransport " + ex.Message);
            }
        }

        //public JsonResult Get_MaxRackNo(Int16 RM_Cate_ID)
        //{
        //    return Json(_irack.GetNewRackNo(RM_Cate_ID).Result);
        //}
    }
}
