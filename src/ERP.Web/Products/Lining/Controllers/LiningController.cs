using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Quality.Controllers
{
    [AuthLogin]
    [Area("Lining")]
    public class LiningController : Controller
    {
        LiningDetails _lining = new LiningDetails();
        IHostingEnvironment _env;
        ILiningContract _ilining;

        public LiningController(IHostingEnvironment env, ILiningContract ql)
        {
            _env = env;
            _ilining = ql;
        }

        public ActionResult CreateLining()
        {
            try
            {
                _lining = new LiningDetails();
                return View(_lining);
            }
            catch (Exception ex)
            {
                return Json("CreateLining " + ex.Message);
            }
        }

        public ActionResult LiningList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("LiningList " + ex.Message);
            }
        }

        public ActionResult LiningList_Partial(String search)
        {
            try
            {
                return PartialView("_LiningList", _ilining.GetLiningList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("LiningList_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateLining(LiningDetails LN)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _ilining.CheckDuplicate(LN.LiningName).Result;
                    if (duplicate == 0)
                    {
                        LN.EntryDate = DateTime.Now.Date;
                        LN.Sessionyear = Helper.Create_Session();
                        LN.UserID = HttpContext.Session.GetInt32("userid").Value;
                        LN.LiningID = _ilining.GetNewLiningId().Result;
                        string result = _ilining.Post(LN).Result;
                        ModelState.Clear();
                        return Ok("Record Save");
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(LN);
            }
            catch (Exception ex)
            {
                return Json("CreateLining " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditLining")]
        public IActionResult EditLining(LiningDetails LN)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _ilining.Put(LN).Result;
                    ModelState.Clear();
                    return Ok("Record Edit.");
                }
                return View(LN);
            }
            catch (Exception ex)
            {
                return Json("EditLining " + ex.Message);
            }
        }

        public ActionResult EditLining(int id)
        {
            try
            {
                _lining = new LiningDetails();
                _lining = _ilining.Get(id).Result;
                return View(_lining);
            }
            catch (Exception ex)
            {
                return Json("EditLining " + ex.Message);
            }
        }

        public ActionResult DeleteLining(int id)
        {
            try
            {
                _ilining.Delete(id);
                return RedirectToAction("LiningList");
            }
            catch (Exception ex)
            {
                return Json("DeleteLining " + ex.Message);
            }
        }
    }
}
