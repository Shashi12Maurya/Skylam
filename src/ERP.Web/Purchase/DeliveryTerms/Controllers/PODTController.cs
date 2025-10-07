using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.DeliveryTerms.Controllers
{
    [AuthLogin]
    [Area("DeliveryTerms")]
    public class PODTController : Controller
    {
        PODeliveryTerms _podt = new PODeliveryTerms();
        IHostingEnvironment _env;
        IPODTContract _ipodt;

        public PODTController(IHostingEnvironment env, IPODTContract podt)
        {
            _env = env;
            _ipodt = podt;
        }

        public ActionResult PODTList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("PODTList " + ex.Message);
            }
        }

        public ActionResult PODTList_Partial(String search)
        {
            try
            {
                return PartialView("_PODTList", _ipodt.GetPODTList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("PODTList_Partial " + ex.Message);
            }
        }

        public ActionResult CreatePODT()
        {
            try
            {
                _podt = new PODeliveryTerms();
                return View(_podt);
            }
            catch (Exception ex)
            {
                return Json("CreatePODT " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreatePODT(PODeliveryTerms PDS)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _ipodt.CheckDuplicate(PDS.DT).Result;
                    if (duplicate == 0)
                    {
                        PDS.DTId = _ipodt.GetNewPODTId().Result;
                        PDS.EntryDate = DateTime.Now.Date;
                        PDS.SessionYear = Helper.Create_Session();
                        PDS.UserId = HttpContext.Session.GetInt32("userid").Value;

                        string result = _ipodt.Post(PDS).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(PDS);
            }
            catch (Exception ex)
            {
                return Json("CreatePODT " + ex.Message);
            }
        }

        public ActionResult EditPODT(int id)
        {
            try
            {
                _podt = new PODeliveryTerms();
                _podt = _ipodt.Get(id).Result;
                return View(_podt);
            }
            catch (Exception ex)
            {
                return Json("EditPODT " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditPODT")]
        public IActionResult EditPODT(PODeliveryTerms PDS)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _ipodt.Put(PDS).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(PDS);
            }
            catch (Exception ex)
            {
                return Json("EditPODT " + ex.Message);
            }
        }

        public ActionResult DeletePODT(int id)
        {
            try
            {
                _ipodt.Delete(id);
                return RedirectToAction("PODTList");
            }
            catch (Exception ex)
            {
                return Json("DeletePODT " + ex.Message);
            }
        }
    }
}
