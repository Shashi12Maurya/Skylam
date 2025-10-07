using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.PressMaster.Controllers
{
    [AuthLogin]
    [Area("PressMaster")]
    public class PressMasterController : Controller
    {
        TblPressMaster _oTblPressMaster = new TblPressMaster();
        IHostingEnvironment _env;
         IPressMasterContract _iPressMaster;

        public PressMasterController(IHostingEnvironment env, IPressMasterContract un)
        {
            _env = env;
            _iPressMaster = un;
        }

        public ActionResult PressMasterList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("PressMasterList " + ex.Message);
            }
        }

        public ActionResult PressMasterList_Partial(String search)
        {
            try
            {
                return PartialView("_PressMasterList", _iPressMaster.GetPressMasterList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("PressMasterList_Partial " + ex.Message);
            }
        }

        public ActionResult CreatePressMaster()
        {
			try
            {
                _oTblPressMaster = new TblPressMaster();
                return View(_oTblPressMaster);
            }
            catch (Exception ex)
            {
                return Json("CreatePressMaster " + ex.Message);
            }
        }

   

        [HttpPost]
        public IActionResult CreatePressMaster(TblPressMaster _oTblPressMaster)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iPressMaster.CheckDuplicate(_oTblPressMaster.PressName).Result;
                    if (duplicate == 0)
                    {
                        _oTblPressMaster.EntryDate = DateTime.Now.Date;
                        _oTblPressMaster.SessionYear = Helper.Create_Session();
                        _oTblPressMaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                       
                        string result = _iPressMaster.Post(_oTblPressMaster).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(_oTblPressMaster);
            }
            catch (Exception ex)
            {
                return Json("CreatePressMaster " + ex.Message);
            }
        }
        public ActionResult DeletePressMaster(int id)
        {
            try
            {
				_iPressMaster.Delete(id);
                return RedirectToAction("PressMasterList");
            }
            catch (Exception ex)
            {
                return Json("DeletePressMaster " + ex.Message);
            }
        }

        public ActionResult EditPressMaster(int id)
        {
            try
            {
                _oTblPressMaster = new TblPressMaster();
                _oTblPressMaster = _iPressMaster.Get(id).Result;
                return View(_oTblPressMaster);
            }
            catch (Exception ex)
            {
                return Json("EditPressMaster " + ex.Message);
            }
        }
        [HttpPost, ActionName("EditPressMaster")]
        public IActionResult EditPressMaster(TblPressMaster _oTblPressMaster)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iPressMaster.Put(_oTblPressMaster).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(_oTblPressMaster);
            }
            catch (Exception ex)
            {
                return Json("EditPressMaster " + ex.Message);
            }
        }
    }
}
