using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Trimming.Controllers
{
    [AuthLogin]
    [Area("Trimming")]
    public class TrimmingController : Controller
    {
        TrimmingDetails _trimming = new TrimmingDetails();
        IHostingEnvironment _env;
        ITrimmingContract _itrimming;

        public TrimmingController(IHostingEnvironment env, ITrimmingContract trim)
        {
            _env = env;
            _itrimming = trim;
        }

        public ActionResult TrimmingList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("TrimmingList " + ex.Message);
            }
        }

        public ActionResult TrimmingList_Partial(String search)
        {
            try
            {
                return PartialView("_TrimmingList", _itrimming.GetTrimmingList(search).Result);

            }
            catch (Exception ex)
            {
                return Json("TrimmingList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateTrimming()
        {
            try
            {
                _trimming = new TrimmingDetails();
                return View(_trimming);
            }
            catch (Exception ex)
            {
                return Json("CreateTrimming " + ex.Message);
            }
        }

        public ActionResult DeleteTrimming(int id)
        {
            try
            {
                _itrimming.Delete(id);
                return RedirectToAction("TrimmingList");
            }
            catch (Exception ex)
            {
                return Json("DeleteTrimming " + ex.Message);
            }
        }

        public ActionResult EditTrimming(int id)
        {
            try
            {
                _trimming = new TrimmingDetails();
                _trimming = _itrimming.Get(id).Result;
                return View(_trimming);
            }
            catch (Exception ex)
            {
                return Json("EditTrimming " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateTrimming(TrimmingDetails Trim)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _itrimming.CheckDuplicate(Trim.TrimmingName).Result;
                    if (duplicate == 0)
                    {
                        Trim.EntryDate = DateTime.Now.Date;
                        Trim.SessionYear = Helper.Create_Session();
                        Trim.UserID = HttpContext.Session.GetInt32("userid").Value;
                        Trim.TrimmingId = _itrimming.GetNewTrimmingId().Result;
                        string result = _itrimming.Post(Trim).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(Trim);
            }
            catch (Exception ex)
            {
                return Json("CreateTrimming " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditTrimming")]
        public IActionResult EditTrimming(TrimmingDetails Trim)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _itrimming.Put(Trim).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(Trim);
            }
            catch (Exception ex)
            {
                return Json("EditTrimming " + ex.Message);
            }
        }
    }
}
