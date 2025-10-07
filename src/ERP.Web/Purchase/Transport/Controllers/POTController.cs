using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Transport.Controllers
{
    [AuthLogin]
    [Area("Transport")]
    public class POTController : Controller
    {
        POTransportDetails _pot = new POTransportDetails();
        IHostingEnvironment _env;
        IPOTContract _ipot;

        public POTController(IHostingEnvironment env, IPOTContract pot)
        {
            _env = env;
            _ipot = pot;
        }

        public ActionResult POTList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("POTList " + ex.Message);
            }
        }

        public ActionResult POTList_Partial(String search)
        {
            try
            {
                return PartialView("_POTList", _ipot.GetPOTList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("POTList_Partial " + ex.Message);
            }
        }

        public ActionResult CreatePOT()
        {
            try
            {
                _pot = new POTransportDetails();
                return View(_pot);
            }
            catch (Exception ex)
            {
                return Json("CreatePOT " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreatePOT(POTransportDetails TD)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _ipot.CheckDuplicate(TD.POTransport).Result;
                    if (duplicate == 0)
                    {
                        TD.POTransportId = _ipot.GetNewPOTId().Result;
                        TD.EntryDate = DateTime.Now.Date;
                        TD.SessionYear = Helper.Create_Session();
                        TD.UserId = HttpContext.Session.GetInt32("userid").Value;

                        string result = _ipot.Post(TD).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(TD);
            }
            catch (Exception ex)
            {
                return Json("CreatePOT " + ex.Message);
            }
        }

        public ActionResult EditPOT(int id)
        {
            try
            {
                _pot = new POTransportDetails();
                _pot = _ipot.Get(id).Result;
                return View(_pot);
            }
            catch (Exception ex)
            {
                return Json("EditPOT " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditPOT")]
        public IActionResult EditPOT(POTransportDetails TD)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _ipot.Put(TD).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(TD);
            }
            catch (Exception ex)
            {
                return Json("EditPOT " + ex.Message);
            }
        }

        public ActionResult DeletePOT(int id)
        {
            try
            {
                _ipot.Delete(id);
                return RedirectToAction("POTList");
            }
            catch (Exception ex)
            {
                return Json("DeletePOT " + ex.Message);
            }
        }
    }
}
