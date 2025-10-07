using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Trimming.Controllers
{
    [AuthLogin]
    [Area("Designer")]
    public class DesignerController : Controller
    {
        DesignerDetails _designer = new DesignerDetails();
        IHostingEnvironment _env;
        IDesignerContract _idesigner;

        public DesignerController(IHostingEnvironment env, IDesignerContract designer)
        {
            _env = env;
            _idesigner = designer;
        }

        public ActionResult DesignerList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("DesignerList " + ex.Message);
            }
        }

        public ActionResult DesignerList_Partial(String search)
        {
            try
            {
                return PartialView("_DesignerList", _idesigner.GetDesignerList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("DesignerList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateDesigner()
        {
            try
            {
                _designer = new DesignerDetails();
                return View(_designer);
            }
            catch (Exception ex)
            {
                return Json("CreateDesigner " + ex.Message);
            }
        }

        public ActionResult DeleteDesigner(int id)
        {
            try
            {
                _idesigner.Delete(id);
                return RedirectToAction("DesignerList");
            }
            catch (Exception ex)
            {
                return Json("DeleteDesigner " + ex.Message);
            }
        }

        public ActionResult EditDesigner(int id)
        {
            try
            {
                _designer = new DesignerDetails();
                _designer = _idesigner.Get(id).Result;
                return View(_designer);
            }
            catch (Exception ex)
            {
                return Json("EditDesigner " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateDesigner(DesignerDetails Designer)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _idesigner.CheckDuplicate(Designer.DesignerName).Result;
                    if (duplicate == 0)
                    {
                        Designer.EntryDate = DateTime.Now.Date;
                        Designer.SessionYear = Helper.Create_Session();
                        Designer.UserID = HttpContext.Session.GetInt32("userid").Value;
                        Designer.DesignerId = _idesigner.GetNewDesignerId().Result;
                        string result = _idesigner.Post(Designer).Result;
                        ModelState.Clear();
                        return Ok("Record Save");
                    }
                    else
                    {
                        return BadRequest("1");
                    }

                }
                return View(Designer);
            }
            catch (Exception ex)
            {
                return Json("CreateDesigner " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditDesigner")]
        public IActionResult EditDesigner(DesignerDetails Designer)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _idesigner.Put(Designer).Result;
                    ModelState.Clear();
                    return Ok("Record Edit.");
                }
                return View(Designer);
            }
            catch (Exception ex)
            {
                return Json("EditDesigner " + ex.Message);
            }
        }
    }
}
