using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Trimming.Controllers
{
    [AuthLogin]
    [Area("Backing")]
    public class BackingController : Controller
    {
        BackingDetails _backing = new BackingDetails();
        IHostingEnvironment _env;
        IBackingContract _ibacking;

        public BackingController(IHostingEnvironment env, IBackingContract back)
        {
            _env = env;
            _ibacking = back;
        }

        public ActionResult BackingList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("BackingList " + ex.Message);
            }
        }

        public ActionResult BackingList_Partial(String search)
        {
            try
            {
                return PartialView("_BackingList", _ibacking.GetBackingList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("BackingList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateBacking()
        {
            try
            {
                _backing = new BackingDetails();
                return View(_backing);
            }
            catch (Exception ex)
            {
                return Json("CreateBacking " + ex.Message);
            }
        }

        public ActionResult DeleteWax(int id)
        {
            try
            {
                _ibacking.Delete(id);
                return RedirectToAction("BackingList");
            }
            catch (Exception ex)
            {
                return Json("DeleteWax " + ex.Message);
            }
        }

        public ActionResult EditBacking(int id)
        {
            try
            {
                _backing = new BackingDetails();
                _backing = _ibacking.Get(id).Result;
                return View(_backing);
            }
            catch (Exception ex)
            {
                return Json("EditBacking " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateBacking(BackingDetails Back)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _ibacking.CheckDuplicate(Back.BackingName).Result;
                    if (duplicate == 0)
                    {
                        Back.EntryDate = DateTime.Now.Date;
                        Back.SessionYear = Helper.Create_Session();
                        Back.UserID = HttpContext.Session.GetInt32("userid").Value;
                        Back.BackingId = _ibacking.GetNewBackingId().Result;
                        string result = _ibacking.Post(Back).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }

                }
                return View(Back);
            }
            catch (Exception ex)
            {
                return Json("CreateBacking " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditBacking")]
        public IActionResult EditBacking(BackingDetails Back)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _ibacking.Put(Back).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(Back);
            }
            catch (Exception ex)
            {
                return Json("EditBacking " + ex.Message);
            }
        }
    }
}
