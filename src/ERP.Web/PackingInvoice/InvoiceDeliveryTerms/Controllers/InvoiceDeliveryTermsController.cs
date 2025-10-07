using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.InvoiceDeliveryTerms.Controllers
{
    [AuthLogin]
    [Area("InvoiceDeliveryTerms")]
    public class InvoiceDeliveryTermsController : Controller
    {
        InvoiceDeliveryTermsDetails _InvoiceDeliveryTerms = new InvoiceDeliveryTermsDetails();
        IHostingEnvironment _env;
        IInvoiceDeliveryTermsContract _iInvoiceDeliveryTerms;

        public InvoiceDeliveryTermsController(IHostingEnvironment env, IInvoiceDeliveryTermsContract InvoiceDeliveryTerms)
        {
            _env = env;
            _iInvoiceDeliveryTerms = InvoiceDeliveryTerms;
        }

        public ActionResult InvoiceDeliveryTermsList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("InvoiceDeliveryTermsList " + ex.Message);
            }
        }

        public ActionResult InvoiceDeliveryTermsList_Partial(String search)
        {
            try
            {
                return PartialView("_InvoiceDeliveryTermsList", _iInvoiceDeliveryTerms.GetInvoiceDeliveryTermsList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("InvoiceDeliveryTermsList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateInvoiceDeliveryTerms()
        {
            try
            {
                _InvoiceDeliveryTerms = new InvoiceDeliveryTermsDetails();
                return View(_InvoiceDeliveryTerms);
            }
            catch (Exception ex)
            {
                return Json("CreateInvoiceDeliveryTerms " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateInvoiceDeliveryTerms(InvoiceDeliveryTermsDetails _oidtdetails)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iInvoiceDeliveryTerms.CheckDuplicate(_oidtdetails.InvoiceDeliveryTermsName).Result;
                    if (duplicate == 0)
                    {
                        _oidtdetails.InvoiceDeliveryTermsId = 0;
                        _oidtdetails.EntryDate = DateTime.Now.Date;
                        _oidtdetails.SessionYear = Helper.Create_Session();
                        _oidtdetails.UserId = HttpContext.Session.GetInt32("userid").Value;

                        string result = _iInvoiceDeliveryTerms.Post(_oidtdetails).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(_oidtdetails);
            }
            catch (Exception ex)
            {
                return Json("CreateInvoiceDeliveryTerms " + ex.Message);
            }
        }

        public ActionResult EditInvoiceDeliveryTerms(int id)
        {
            try
            {
                _InvoiceDeliveryTerms = new InvoiceDeliveryTermsDetails();
                _InvoiceDeliveryTerms = _iInvoiceDeliveryTerms.Get(id).Result;
                return View(_InvoiceDeliveryTerms);
            }
            catch (Exception ex)
            {
                return Json("EditInvoiceDeliveryTerms " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditInvoiceDeliveryTerms")]
        public IActionResult EditInvoiceDeliveryTerms(InvoiceDeliveryTermsDetails _oidtdetails)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iInvoiceDeliveryTerms.Put(_oidtdetails).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(_oidtdetails);
            }
            catch (Exception ex)
            {
                return Json("EditInvoiceDeliveryTerms " + ex.Message);
            }
        }

        public ActionResult DeleteInvoiceDeliveryTerms(int id)
        {
            try
            {
                string result = _iInvoiceDeliveryTerms.Delete(id).Result;
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteInvoiceDeliveryTerms " + ex.Message);
            }
        }
    }
}
