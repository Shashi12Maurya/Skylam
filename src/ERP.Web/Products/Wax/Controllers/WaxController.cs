using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Trimming.Controllers
{
    [AuthLogin]
    [Area("Wax")]
    public class WaxController : Controller
    {
        WaxDetails _wax = new WaxDetails();
        IHostingEnvironment _env;
        IWaxContract _iwax;

        public WaxController(IHostingEnvironment env, IWaxContract wax)
        {
            _env = env;
            _iwax = wax;
        }

        public ActionResult WaxList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("WaxList " + ex.Message);
            }
        }

        public ActionResult WaxList_Partial(String search)
        {
            try
            {
                return PartialView("_WaxList", _iwax.GetWaxList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("WaxList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateWax()
        {
            try
            {
                _wax = new WaxDetails();
                return View(_wax);
            }
            catch (Exception ex)
            {
                return Json("CreateWax " + ex.Message);
            }
        }

        public ActionResult DeleteWax(int id)
        {
            try
            {
                _iwax.Delete(id);
                return RedirectToAction("WaxList");
            }
            catch (Exception ex)
            {
                return Json("DeleteWax " + ex.Message);
            }
        }

        public ActionResult EditWax(int id)
        {
            try
            {
                _wax = new WaxDetails();
                _wax = _iwax.Get(id).Result;
                return View(_wax);
            }
            catch (Exception ex)
            {
                return Json("EditWax " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateWax(WaxDetails Wax)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iwax.CheckDuplicate(Wax.WaxName).Result;
                    if (duplicate == 0)
                    {
                        Wax.EntryDate = DateTime.Now.Date;
                        Wax.SessionYear = Helper.Create_Session();
                        Wax.UserID = HttpContext.Session.GetInt32("userid").Value;
                        Wax.WaxID = _iwax.GetNewWaxId().Result;
                        string result = _iwax.Post(Wax).Result;
                        ModelState.Clear();
                        return Ok("Record Save");
                    }
                    else
                    {
                        return BadRequest("1");
                    }

                }
                return View(Wax);
            }
            catch (Exception ex)
            {
                return Json("CreateWax " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditWax")]
        public IActionResult EditWax(WaxDetails Wax)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iwax.Put(Wax).Result;
                    ModelState.Clear();
                    return Ok("Record Edit.");
                }
                return View(Wax);
            }
            catch (Exception ex)
            {
                return Json("EditWax " + ex.Message);
            }
        }
    }
}
