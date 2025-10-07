using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.InvoiceSetting.Controllers
{
    [AuthLogin]
    [Area("InvoiceSetting")]
    public class InvoiceSettingController : Controller
    {
        InvoiceSettingDetails _invoicesettingdetails = new InvoiceSettingDetails();
        IHostingEnvironment _env;
        IInvoiceSettingContract _iinvoicesetting;

        public InvoiceSettingController(IHostingEnvironment env, IInvoiceSettingContract invoicesetting)
        {
            _env = env;
            _iinvoicesetting = invoicesetting;
        }

        public ActionResult CreateInvoiceSetting()
        {
            try
            {
                _invoicesettingdetails = new InvoiceSettingDetails();
                _invoicesettingdetails = _iinvoicesetting.GetInvoiceSettingDetails().Result;
                if (_invoicesettingdetails == null)
                {
                    _invoicesettingdetails = new InvoiceSettingDetails();
                    _invoicesettingdetails.InvoiceSettingID = 0;
                    _invoicesettingdetails.Declaration1 = "-";
                    _invoicesettingdetails.Declaration2 = "-";
                    _invoicesettingdetails.Declaration3 = "-";
                    _invoicesettingdetails.InvoicePrefix = "-";
                    _invoicesettingdetails.Prop_authorize = "-";
                    _invoicesettingdetails.BankDetails = "-";
                }
                return View(_invoicesettingdetails);
            }
            catch (Exception ex)
            {
                return Json("CreateInvoiceSetting " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateInvoiceSetting(InvoiceSettingDetails _invoicesetting)
        {
            try
            {
                string result;
                InvoiceSettingDetails _inv = new InvoiceSettingDetails();
                if (ModelState.IsValid)
                {
                    if (_invoicesetting.InvoiceSettingID != 0)
                    {
                        result = _iinvoicesetting.Put(_invoicesetting).Result;
                        ModelState.Clear();
                    }
                    else
                    {
                        _inv.InvoiceSettingID = 1;
                        _inv.Declaration1 = _invoicesetting.Declaration1;
                        _inv.Declaration2 = _invoicesetting.Declaration2;
                        _inv.Declaration3 = _invoicesetting.Declaration3;
                        _inv.InvoicePrefix = _invoicesetting.InvoicePrefix;
                        _inv.Prop_authorize = _invoicesetting.Prop_authorize;
                        _inv.BankDetails = _invoicesetting.BankDetails;
                        result = _iinvoicesetting.Post(_inv).Result;
                    }
                    ModelState.Clear();
                    return Ok(result);
                }
                else
                {
                    return BadRequest("1");
                }
            }
            catch (Exception ex)
            {
                return Json("CreateInvoiceSetting " + ex.Message);
            }
        }
    }
}
