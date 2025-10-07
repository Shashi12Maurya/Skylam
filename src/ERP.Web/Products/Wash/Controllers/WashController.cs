using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Quality.Controllers
{
    [AuthLogin]
    [Area("Wash")]
    public class WashController : Controller
    {
        WashDetails _wash = new WashDetails();
        IHostingEnvironment _env;
        IWashContract _iwash;

        public WashController(IHostingEnvironment env, IWashContract IWC)
        {
            _env = env;
            _iwash = IWC;
        }

        public ActionResult CreateWash()
        {
            try
            {
                _wash = new WashDetails();
                return View(_wash);
            }
            catch (Exception ex)
            {
                return Json("CreateWash " + ex.Message);
            }
        }

        public ActionResult WashList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("WashList " + ex.Message);
            }
        }

        public ActionResult WashList_Partial(String search)
        {
            try
            {
                return PartialView("_WashList", _iwash.GetWashList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("WashList_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateWash(WashDetails WD)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iwash.CheckDuplicate(WD.Wash).Result;
                    if (duplicate == 0)
                    {
                        WD.EntryDate = DateTime.Now.Date;
                        WD.Sessionyear = Helper.Create_Session();
                        WD.UserID = HttpContext.Session.GetInt32("userid").Value;
                        WD.WashID = _iwash.GetNewWashId().Result;
                        string result = _iwash.Post(WD).Result;
                        ModelState.Clear();
                        return Ok("Record Save");
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(WD);
            }
            catch (Exception ex)
            {
                return Json("CreateWash " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditWash")]
        public IActionResult EditWash(WashDetails LN)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iwash.Put(LN).Result;
                    ModelState.Clear();
                    return Ok("Record Edit.");
                }
                return View(LN);
            }
            catch (Exception ex)
            {
                return Json("EditWash " + ex.Message);
            }
        }

        public ActionResult EditWash(int id)
        {
            try
            {
                _wash = new WashDetails();
                _wash = _iwash.Get(id).Result;
                return View(_wash);
            }
            catch (Exception ex)
            {
                return Json("EditWash " + ex.Message);
            }
        }

        public ActionResult DeleteWash(int id)
        {
            try
            {
                _iwash.Delete(id);
                return RedirectToAction("WashList");
            }
            catch (Exception ex)
            {
                return Json("DeleteWash " + ex.Message);
            }
        }
    }
}
