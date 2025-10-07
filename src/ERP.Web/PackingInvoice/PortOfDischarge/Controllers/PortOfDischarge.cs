using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.PortOfDischarge.Controllers
{
    [AuthLogin]
    [Area("PortOfDischarge")]
    public class PortOfDischargeController : Controller
    {
        PortOfDischargeDetails _PortOfDischarge = new PortOfDischargeDetails();
        IHostingEnvironment _env;
        IPortOfDischargeContract _iPortOfDischarge;

        public PortOfDischargeController(IHostingEnvironment env, IPortOfDischargeContract PortOfDischarge)
        {
            _env = env;
            _iPortOfDischarge = PortOfDischarge;
        }

        public ActionResult PortOfDischargeList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("PortOfDischargeList " + ex.Message);
            }
        }

        public ActionResult PortOfDischargeList_Partial(String search)
        {
            try
            {
                return PartialView("_PortOfDischargeList", _iPortOfDischarge.GetPortOfDischargeList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("PortOfDischargeList_Partial " + ex.Message);
            }
        }

        public ActionResult CreatePortOfDischarge()
        {
            try
            {
                _PortOfDischarge = new PortOfDischargeDetails();
                return View(_PortOfDischarge);
            }
            catch (Exception ex)
            {
                return Json("CreatePortOfDischarge " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreatePortOfDischarge(PortOfDischargeDetails POD)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iPortOfDischarge.CheckDuplicate(POD.PortOfDischargeName).Result;
                    if (duplicate == 0)
                    {
                        POD.PortOfDischargeId = 0;
                        POD.EntryDate = DateTime.Now.Date;
                        POD.SessionYear = Helper.Create_Session();
                        POD.UserId = HttpContext.Session.GetInt32("userid").Value;

                        string result = _iPortOfDischarge.Post(POD).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(POD);
            }
            catch (Exception ex)
            {
                return Json("CreatePortOfDischarge " + ex.Message);
            }
        }

        public ActionResult EditPortOfDischarge(int id)
        {
            try
            {
                _PortOfDischarge = new PortOfDischargeDetails();
                _PortOfDischarge = _iPortOfDischarge.Get(id).Result;
                return View(_PortOfDischarge);
            }
            catch (Exception ex)
            {
                return Json("EditPortOfDischarge" + ex.Message);
            }
        }

        [HttpPost, ActionName("EditPortOfDischarge")]
        public IActionResult EditPortOfDischarge(PortOfDischargeDetails POD)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iPortOfDischarge.Put(POD).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(POD);
            }
            catch (Exception ex)
            {
                return Json("EditPortOfDischarge " + ex.Message);
            }
        }

        public ActionResult DeletePortOfDischarge(int id)
        {
            try
            {
                string result = _iPortOfDischarge.Delete(id).Result;
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Json("DeletePortOfDischarge" + ex.Message);
            }
        }
    }
}
