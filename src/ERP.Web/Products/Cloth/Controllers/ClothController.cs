using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Cloth.Controllers
{
    [AuthLogin]
    [Area("Cloth")]
    public class ClothController : Controller
    {
        ClothDetails _color = new ClothDetails();
        IHostingEnvironment _env;
        IClothContract _icloth;

        public ClothController(IHostingEnvironment env, IClothContract cl)
        {
            _env = env;
            _icloth = cl;
        }

        public ActionResult CreateCloth()
        {
            try
            {
                _color = new ClothDetails();
                return View(_color);
            }
            catch (Exception ex)
            {
                return Json("CreateCloth " + ex.Message);
            }
        }

        public ActionResult ClothList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("ClothList " + ex.Message);
            }
        }

        public ActionResult ClothList_Partial(String search)
        {
            try
            {
                return PartialView("_ClothList", _icloth.GetClothList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("ClothList_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateCloth(ClothDetails CL)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _icloth.CheckDuplicate(CL.Chname).Result;
                    if (duplicate == 0)
                    {
                        CL.SessionYear = Helper.Create_Session();
                        CL.UserId = HttpContext.Session.GetInt32("userid").Value;
                        CL.Chid = _icloth.GetNewClothId().Result;
                        string result = _icloth.Post(CL).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(CL);
            }
            catch (Exception ex)
            {
                return Json("CreateCloth " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditCloth")]
        public IActionResult EditSize(ClothDetails CL)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _icloth.Put(CL).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(CL);
            }
            catch (Exception ex)
            {
                return Json("EditSize " + ex.Message);
            }
        }

        public ActionResult EditCloth(int id)
        {
            try
            {
                _color = new ClothDetails();
                _color = _icloth.Get(id).Result;
                return View(_color);
            }
            catch (Exception ex)
            {
                return Json("EditCloth " + ex.Message);
            }
        }

        public ActionResult DeleteCloth(int id)
        {
            try
            {
                _icloth.Delete(id);
                return RedirectToAction("ClothList");
            }
            catch (Exception ex)
            {
                return Json("DeleteCloth " + ex.Message);
            }
        }

    }
}
