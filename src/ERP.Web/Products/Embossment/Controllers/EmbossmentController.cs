using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Unit.Controllers
{
    [AuthLogin]
    [Area("Embossment")]
    public class EmbossmentController : Controller
    {
        EmbossmentDetails _embossment = new EmbossmentDetails();
        IHostingEnvironment _env;
        IEmbossmentContract _iembossment;

        public EmbossmentController(IHostingEnvironment env, IEmbossmentContract emb)
        {
            _env = env;
            _iembossment = emb;
        }

        public ActionResult EmbossmentList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("EmbossmentList " + ex.Message);
            }
        }

        public ActionResult EmbossmentList_Partial(String search)
        {
            try
            {
                return PartialView("_EmbossmentList", _iembossment.GetEmbossmentList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("EmbossmentList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateEmbossment()
        {
            try
            {
                _embossment = new EmbossmentDetails();
                return View(_embossment);
            }
            catch (Exception ex)
            {
                return Json("CreateEmbossment " + ex.Message);
            }
        }

        public ActionResult EditEmbossment(int id)
        {
            try
            {
                _embossment = new EmbossmentDetails();
                _embossment = _iembossment.Get(id).Result;
                return View(_embossment);
            }
            catch (Exception ex)
            {
                return Json("EditEmbossment " + ex.Message);
            }
        }

        public ActionResult DeleteEmbossment(int id)
        {
            try
            {
                _iembossment.Delete(id);
                return RedirectToAction("EmbossmentList");
            }
            catch (Exception ex)
            {
                return Json("DeleteEmbossment " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateEmbossment(EmbossmentDetails EMB)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iembossment.CheckDuplicate(EMB.EmbossmentName).Result;
                    if (duplicate == 0)
                    {
                        EMB.EntryDate = DateTime.Now.Date;
                        EMB.SessionYear = Helper.Create_Session();
                        EMB.UserID = HttpContext.Session.GetInt32("userid").Value;
                        EMB.EmbossmentId = _iembossment.GetNewEmbossmentId().Result;
                        string result = _iembossment.Post(EMB).Result;
                        ModelState.Clear();
                        return Ok("Record Save");
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(EMB);
            }
            catch (Exception ex)
            {
                return Json("CreateEmbossment " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditEmbossment")]
        public IActionResult EditEmbossment(EmbossmentDetails EMB)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iembossment.Put(EMB).Result;
                    ModelState.Clear();
                    return Ok("Record Edit.");
                }
                return View(EMB);
            }
            catch (Exception ex)
            {
                return Json("EditEmbossment " + ex.Message);
            }
        }
    }
}
