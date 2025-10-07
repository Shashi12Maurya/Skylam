using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.MetalPart.Controllers
{
    [AuthLogin]
    [Area("MetalPart")]
    public class MetalPartController : Controller
    {
        MetalPartDetails _metal = new MetalPartDetails();
        IHostingEnvironment _env;
        IMetalPartContract _imetal;

        public MetalPartController(IHostingEnvironment env, IMetalPartContract mt)
        {
            _env = env;
            _imetal = mt;
        }

        public ActionResult CreateMetalPart()
        {
            try
            {
                _metal = new MetalPartDetails();
                return View(_metal);
            }
            catch (Exception ex)
            {
                return Json("CreateMetalPart " + ex.Message);
            }
        }

        public ActionResult MetalPartList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("MetalPartList " + ex.Message);
            }
        }

        public ActionResult MetalPartList_Partial(String search)
        {
            try
            {
                return PartialView("_MetalPartList", _imetal.GetMetalPartList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("MetalPartList_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateMetalPart(MetalPartDetails MT)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _imetal.CheckDuplicate(MT.MepName).Result;
                    if (duplicate == 0)
                    {
                        MT.EntryDate = DateTime.Now.Date;
                        MT.SessionYear = Helper.Create_Session();
                        MT.UserId = HttpContext.Session.GetInt32("userid").Value;
                        MT.MepId = _imetal.GetNewMetalPartId().Result;
                        string result = _imetal.Post(MT).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(MT);
            }
            catch (Exception ex)
            {
                return Json("CreateMetalPart " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditMetalPart")]
        public IActionResult EditMetalPart(MetalPartDetails MT)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _imetal.Put(MT).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(MT);
            }
            catch (Exception ex)
            {
                return Json("EditMetalPart " + ex.Message);
            }
        }

        public ActionResult EditMetalPart(int id)
        {
            try
            {
                _metal = new MetalPartDetails();
                _metal = _imetal.Get(id).Result;
                return View(_metal);
            }
            catch (Exception ex)
            {
                return Json("EditMetalPart " + ex.Message);
            }
        }

        public ActionResult DeleteMetalPart(int id)
        {
            try
            {
                _imetal.Delete(id);
                return RedirectToAction("MetalPartList");
            }
            catch (Exception ex)
            {
                return Json("DeleteMetalPart " + ex.Message);
            }
        }
    }
}
