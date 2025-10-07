using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Department.Controllers
{
    [AuthLogin]
    [Area("DayLite")]
    public class DayLiteController : Controller
    {
        TblDayLite _oTblDayLite = new TblDayLite();
        IHostingEnvironment _env;
        IDayLiteContract _iDayLite;

        public DayLiteController(IHostingEnvironment env, IDayLiteContract un)
        {
            _env = env;
            _iDayLite = un;
        }

        public ActionResult DayLiteList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("DayLiteList " + ex.Message);
            }
        }

        public ActionResult DayLiteList_Partial(String search)
        {
            try
            {
                return PartialView("_DayLiteList", _iDayLite.GetDayLiteList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("DayLiteList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateDayLite()
        {
            try
            {
                _oTblDayLite = new TblDayLite();
                return View(_oTblDayLite);
            }
            catch (Exception ex)
            {
                return Json("CreateDayLite " + ex.Message);
            }
        }

        public ActionResult DeleteDayLite(int id)
        {
            try
            {
                _iDayLite.Delete(id);
                return RedirectToAction("DayLiteList");
            }
            catch (Exception ex)
            {
                return Json("DeleteDayLite " + ex.Message);
            }
        }

        public ActionResult EditDayLite(int id)
        {
            try
            {
                _oTblDayLite = new TblDayLite();
                _oTblDayLite = _iDayLite.Get(id).Result;
                return View(_oTblDayLite);
            }
            catch (Exception ex)
            {
                return Json("EditDayLite " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateDayLite(TblDayLite _oTblDayLite)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iDayLite.CheckDuplicate(_oTblDayLite.DayLite).Result;
                    if (duplicate == 0)
                    {
                        _oTblDayLite.EntryDate = DateTime.Now.Date;
                        _oTblDayLite.SessionYear = Helper.Create_Session();
                        _oTblDayLite.UserId = HttpContext.Session.GetInt32("userid").Value;
                       
                        string result = _iDayLite.Post(_oTblDayLite).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(_oTblDayLite);
            }
            catch (Exception ex)
            {
                return Json("CreateDayLite " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditDayLite")]
        public IActionResult EditDayLite(TblDayLite _oTblDayLite)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iDayLite.Put(_oTblDayLite).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(_oTblDayLite);
            }
            catch (Exception ex)
            {
                return Json("EditDayLite " + ex.Message);
            }
        }
    }
}
