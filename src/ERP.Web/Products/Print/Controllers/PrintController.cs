using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Print.Controllers
{
    [AuthLogin]
    [Area("Print")]
    public class PrintController : Controller
    {
        PrintDetails _print = new PrintDetails();
        IHostingEnvironment _env;
        IPrintContract _iprint;

        public PrintController(IHostingEnvironment env, IPrintContract Print)
        {
            _env = env;
            _iprint = Print;
        }

        public ActionResult PrintList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("PrintList " + ex.Message);
            }
        }

        public ActionResult PrintList_Partial(String search)
        {
            try
            {
                return PartialView("_PrintList", _iprint.GetPrintList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("PrintList_Partial " + ex.Message);
            }
        }

        public ActionResult CreatePrint()
        {
            try
            {
                _print = new PrintDetails();
                return View(_print);
            }
            catch (Exception ex)
            {
                return Json("CreatePrint " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreatePrint(PrintDetails PD)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iprint.CheckDuplicate(PD.Print).Result;
                    if (duplicate == 0)
                    {
                        PD.PrintId = _iprint.GetNewPrintId().Result;
                        PD.EntryDate = DateTime.Now.Date;
                        PD.SessionYear = Helper.Create_Session();
                        PD.UserId = HttpContext.Session.GetInt32("userid").Value;

                        string result = _iprint.Post(PD).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(PD);
            }
            catch (Exception ex)
            {
                return Json("CreatePrint " + ex.Message);
            }
        }

        public ActionResult EditPrint(int id)
        {
            try
            {
                _print = new PrintDetails();
                _print = _iprint.Get(id).Result;
                return View(_print);
            }
            catch (Exception ex)
            {
                return Json("EditPrint " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditPrint")]
        public IActionResult EditPrint(PrintDetails PD)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iprint.Put(PD).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(PD);
            }
            catch (Exception ex)
            {
                return Json("EditPrint " + ex.Message);
            }
        }

        public ActionResult DeletePrint(int id)
        {
            try
            {
                _iprint.Delete(id);
                return RedirectToAction("PODTList");
            }
            catch (Exception ex)
            {
                return Json("DeletePrint " + ex.Message);
            }
        }
    }
}
