using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Treatment.Controllers
{
    [AuthLogin]
    [Area("Treatment")]
    public class TreatmentController : Controller
    {
        TreatmentDetails _treatment = new TreatmentDetails();
        IHostingEnvironment _env;
        ITreatmentContract _itreatment;

        public TreatmentController(IHostingEnvironment env, ITreatmentContract treatment)
        {
            _env = env;
            _itreatment = treatment;
        }

        public ActionResult TreatmentList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("TreatmentList " + ex.Message);
            }
        }

        public ActionResult TreatmentList_Partial(String search)
        {
            try
            {
                return PartialView("_TreatmentList", _itreatment.GetTreatmentList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("TreatmentList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateTreatment()
        {
            try
            {
                _treatment = new TreatmentDetails();
                return View(_treatment);
            }
            catch (Exception ex)
            {
                return Json("CreateTreatment " + ex.Message);
            }
        }

        public ActionResult DeleteTreatment(int id)
        {
            try
            {
                _itreatment.Delete(id);
                return RedirectToAction("TreatmentList");
            }
            catch (Exception ex)
            {
                return Json("DeleteTreatment " + ex.Message);
            }
        }

        public ActionResult EditTreatment(int id)
        {
            try
            {
                _treatment = new TreatmentDetails();
                _treatment = _itreatment.Get(id).Result;
                return View(_treatment);
            }
            catch (Exception ex)
            {
                return Json("EditTreatment " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateTreatment(TreatmentDetails Treatment)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _itreatment.CheckDuplicate(Treatment.TreatmentName).Result;
                    if (duplicate == 0)
                    {
                        Treatment.EntryDate = DateTime.Now.Date;
                        Treatment.SessionYear = Helper.Create_Session();
                        Treatment.UserId = HttpContext.Session.GetInt32("userid").Value;
                        Treatment.TreatmentId = _itreatment.GetNewTreatmentId().Result;
                        string result = _itreatment.Post(Treatment).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }

                }
                return View(Treatment);
            }
            catch (Exception ex)
            {
                return Json("CreateTreatment " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditTreatment")]
        public IActionResult EditTreatment(TreatmentDetails Treatment)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _itreatment.Put(Treatment).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(Treatment);
            }
            catch (Exception ex)
            {
                return Json("EditTreatment " + ex.Message);
            }
        }
    }
}
