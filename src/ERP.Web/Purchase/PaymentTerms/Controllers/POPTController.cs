using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.PaymentTerms.Controllers
{
    [AuthLogin]
    [Area("PaymentTerms")]
    public class POPTController : Controller
    {
        POPaymentTerms _popt = new POPaymentTerms();
        IHostingEnvironment _env;
        IPOPTContract _ipopt;

        public POPTController(IHostingEnvironment env, IPOPTContract popt)
        {
            _env = env;
            _ipopt = popt;
        }

        public ActionResult POPTList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("POPTList " + ex.Message);
            }
        }

        public ActionResult POPTList_Partial(String search)
        {
            try
            {
                return PartialView("_POPTList", _ipopt.GetPOPTList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("POPTList_Partial " + ex.Message);
            }
        }

        public ActionResult CreatePOPT()
        {
            try
            {
                _popt = new POPaymentTerms();
                return View(_popt);
            }
            catch (Exception ex)
            {
                return Json("CreatePOPT " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreatePOPT(POPaymentTerms PTS)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _ipopt.CheckDuplicate(PTS.PT).Result;
                    if (duplicate == 0)
                    {
                        PTS.PTId = _ipopt.GetNewPOPTId().Result;
                        PTS.EntryDate = DateTime.Now.Date;
                        PTS.SessionYear = Helper.Create_Session();
                        PTS.UserId = HttpContext.Session.GetInt32("userid").Value;

                        string result = _ipopt.Post(PTS).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(PTS);
            }
            catch (Exception ex)
            {
                return Json("CreatePOPT " + ex.Message);
            }
        }

        public ActionResult EditPOPT(int id)
        {
            try
            {
                _popt = new POPaymentTerms();
                _popt = _ipopt.Get(id).Result;
                return View(_popt);
            }
            catch (Exception ex)
            {
                return Json("EditPOPT " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditPOPT")]
        public IActionResult EditPOPT(POPaymentTerms PTS)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _ipopt.Put(PTS).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(PTS);
            }
            catch (Exception ex)
            {
                return Json("EditPOPT " + ex.Message);
            }
        }

        public ActionResult DeletePOPT(int id)
        {
            try
            {
                _ipopt.Delete(id);
                return RedirectToAction("POPTList");
            }
            catch (Exception ex)
            {
                return Json("DeletePOPT " + ex.Message);
            }
        }
    }
}
