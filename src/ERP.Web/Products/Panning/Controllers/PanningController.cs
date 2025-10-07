using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Panning.Controllers
{
    [AuthLogin]
    [Area("Panning")]
    public class PanningController : Controller
    {
        PanningDetails _panning = new PanningDetails();
        IHostingEnvironment _env;
        IPanningContract _ipanning;

        public PanningController(IHostingEnvironment env, IPanningContract pann)
        {
            _env = env;
            _ipanning = pann;
        }

        public ActionResult CreatePanning()
        {
            try
            {
                _panning = new PanningDetails();
                return View(_panning);
            }
            catch (Exception ex)
            {
                return Json("CreatePanning " + ex.Message);
            }
        }

        public ActionResult PanningList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("PanningList " + ex.Message);
            }
        }

        public ActionResult PanningList_Partial(String search)
        {
            try
            {
                return PartialView("_PanningList", _ipanning.GetPanningList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("PanningList_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreatePanning(PanningDetails PAN)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _ipanning.CheckDuplicate(PAN.PanningName).Result;
                    if (duplicate == 0)
                    {
                        PAN.EntryDate = DateTime.Now.Date;
                        PAN.SessionYear = Helper.Create_Session();
                        PAN.UserId = HttpContext.Session.GetInt32("userid").Value;
                        PAN.PanningId = _ipanning.GetNewPanningId().Result;
                        string result = _ipanning.Post(PAN).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(PAN);
            }
            catch (Exception ex)
            {
                return Json("CreatePanning " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditPanning")]
        public IActionResult EditPanning(PanningDetails PAN)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _ipanning.Put(PAN).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(PAN);
            }
            catch (Exception ex)
            {
                return Json("EditPanning " + ex.Message);
            }
        }

        public ActionResult EditPanning(int id)
        {
            try
            {
                _panning = new PanningDetails();
                _panning = _ipanning.Get(id).Result;
                return View(_panning);
            }
            catch (Exception ex)
            {
                return Json("EditPanning " + ex.Message);
            }
        }

        public ActionResult DeletePanning(int id)
        {
            try
            {
                _ipanning.Delete(id);
                return RedirectToAction("PanningList");
            }
            catch (Exception ex)
            {
                return Json("DeletePanning " + ex.Message);
            }
        }
    }
}
