using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Transport.Controllers
{
    [AuthLogin]
    [Area("TransportMaster")]
    public class TransportController : Controller
    {
        TransportDetails _pot = new TransportDetails();
        IHostingEnvironment _env;
        ITransportContract _ipot;

        public TransportController(IHostingEnvironment env, ITransportContract pot)
        {
            _env = env;
            _ipot = pot;
        }

        public ActionResult TransportList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("TransportList " + ex.Message);
            }
        }

        public ActionResult TransportList_Partial(String search)
        {
            try
            {
                return PartialView("_TranportList", _ipot.GetTransportList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("TransportList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateTransport()
        {
            try
            {
                _pot = new TransportDetails();
                return View(_pot);
            }
            catch (Exception ex)
            {
                return Json("CreateTransport " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateTransport(TransportDetails TD)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _ipot.CheckDuplicate(TD.TranportName).Result;
                    if (duplicate == 0)
                    {
                        TD.TransportId = _ipot.GetNewTransportId().Result;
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
                return Json("CreateTransport " + ex.Message);
            }
        }

        public ActionResult EditTransport(int id)
        {
            try
            {
                _pot = new TransportDetails();
                _pot = _ipot.Get(id).Result;
                return View(_pot);
            }
            catch (Exception ex)
            {
                return Json("EditTransport " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditTransport")]
        public IActionResult EditTransport(TransportDetails TD)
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
                return Json("EditTransport " + ex.Message);
            }
        }

        public ActionResult DeleteTransport(int id)
        {
            try
            {
                _ipot.Delete(id);
                return RedirectToAction("TransportList");
            }
            catch (Exception ex)
            {
                return Json("DeleteTransport " + ex.Message);
            }
        }
    }
}
