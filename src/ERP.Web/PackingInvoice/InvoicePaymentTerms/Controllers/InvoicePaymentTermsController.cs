using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.InvoicePaymentTerms.Controllers
{
    [AuthLogin]
    [Area("InvoicePaymentTerms")]
    public class InvoicePaymentTermsController : Controller
    {
        InvoicePaymentTermsDetails _InvoicePaymentTerms = new InvoicePaymentTermsDetails();
        IHostingEnvironment _env;
        IInvoicePaymentTermsContract _iInvoicePaymentTerms;

        public InvoicePaymentTermsController(IHostingEnvironment env, IInvoicePaymentTermsContract InvoicePaymentTerms)
        {
            _env = env;
            _iInvoicePaymentTerms = InvoicePaymentTerms;
        }

        public ActionResult InvoicePaymentTermsList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("InvoicePaymentTermsList " + ex.Message);
            }
        }

        public ActionResult InvoicePaymentTermsList_Partial(String search)
        {
            try
            {
                return PartialView("_InvoicePaymentTermsList", _iInvoicePaymentTerms.GetInvoicePaymentTermsList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("InvoicePaymentTermsList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateInvoicePaymentTerms()
        {
            try
            {
                _InvoicePaymentTerms = new InvoicePaymentTermsDetails();
                return View(_InvoicePaymentTerms);
            }
            catch (Exception ex)
            {
                return Json("CreateInvoicePaymentTerms " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateInvoicePaymentTerms(InvoicePaymentTermsDetails _oiptdetails)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iInvoicePaymentTerms.CheckDuplicate(_oiptdetails.InvoicePaymentTermsName).Result;
                    if (duplicate == 0)
                    {
                        _oiptdetails.InvoicePaymentTermsId = 0;
                        _oiptdetails.EntryDate = DateTime.Now.Date;
                        _oiptdetails.SessionYear = Helper.Create_Session();
                        _oiptdetails.UserId = HttpContext.Session.GetInt32("userid").Value;

                        string result = _iInvoicePaymentTerms.Post(_oiptdetails).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(_oiptdetails);
            }
            catch (Exception ex)
            {
                return Json("CreateInvoicePaymentTerms " + ex.Message);
            }
        }

        public ActionResult EditInvoicePaymentTerms(int id)
        {
            try
            {
                _InvoicePaymentTerms = new InvoicePaymentTermsDetails();
                _InvoicePaymentTerms = _iInvoicePaymentTerms.Get(id).Result;
                return View(_InvoicePaymentTerms);
            }
            catch (Exception ex)
            {
                return Json("EditInvoicePaymentTerms " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditInvoicePaymentTerms")]
        public IActionResult EditInvoicePaymentTerms(InvoicePaymentTermsDetails _oiptdetails)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iInvoicePaymentTerms.Put(_oiptdetails).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(_oiptdetails);
            }
            catch (Exception ex)
            {
                return Json("EditInvoicePaymentTerms " + ex.Message);
            }
        }

        public ActionResult DeleteInvoicePaymentTerms(int id)
        {
            try
            {
                string result = _iInvoicePaymentTerms.Delete(id).Result;
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteInvoicePaymentTerms " + ex.Message);
            }
        }
    }
}
