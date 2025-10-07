using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.InvoiceNotify.Controllers
{
    [AuthLogin]
    [Area("InvoiceNotify")]
    public class InvoiceNotifyController : Controller
    {
        InvoiceNotifyDetails _InvoiceNotify = new InvoiceNotifyDetails();
        IHostingEnvironment _env;
        IInvoiceNotifyContract _iInvoicNotify;

        public InvoiceNotifyController(IHostingEnvironment env, IInvoiceNotifyContract InvoiceNotify)
        {
            _env = env;
            _iInvoicNotify = InvoiceNotify;
        }

        public ActionResult InvoiceNotifyList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("InvoiceNotifyList " + ex.Message);
            }
        }

        public ActionResult InvoiceNotifyList_Partial(String search)
        {
            try
            {
                return PartialView("_InvoiceNotifyList", _iInvoicNotify.GetInvoiceNotifyList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("InvoiceNotifyList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateInvoiceNotify()
        {
            try
            {
                _InvoiceNotify = new InvoiceNotifyDetails();
                return View(_InvoiceNotify);
            }
            catch (Exception ex)
            {
                return Json("CreateInvoiceNotify" + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateInvoiceNotify(InvoiceNotifyDetails PTS)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iInvoicNotify.CheckDuplicate(PTS.InvoiceNotifyName).Result;
                    if (duplicate == 0)
                    {
                        PTS.InvoiceNotifyId = 0;
                        PTS.EntryDate = DateTime.Now.Date;
                        PTS.SessionYear = Helper.Create_Session();
                        PTS.UserId = HttpContext.Session.GetInt32("userid").Value;

                        string result = _iInvoicNotify.Post(PTS).Result;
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
                return Json("CreateInvoiceNotify" + ex.Message);
            }
        }

        public ActionResult EditInvoiceNotify(int id)
        {
            try
            {
                _InvoiceNotify = new InvoiceNotifyDetails();
                _InvoiceNotify = _iInvoicNotify.Get(id).Result;
                return View(_InvoiceNotify);
            }
            catch (Exception ex)
            {
                return Json("EditInvoiceNotify" + ex.Message);
            }
        }

        [HttpPost, ActionName("EditInvoiceNotify")]
        public IActionResult EditInvoiceNotify(InvoiceNotifyDetails PTS)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iInvoicNotify.Put(PTS).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(PTS);
            }
            catch (Exception ex)
            {
                return Json("EditInvoiceNotify " + ex.Message);
            }
        }

        public ActionResult DeleteInvoiceNotify(int id)
        {
            try
            {
                string result = _iInvoicNotify.Delete(id).Result;
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteInvoiceNotify" + ex.Message);
            }
        }
    }
}
