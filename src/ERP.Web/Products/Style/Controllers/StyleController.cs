using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Style.Controllers
{
    [AuthLogin]
    [Area("Style")]
    public class StyleController : Controller
    {
        StyleDetails _style = new StyleDetails();
        IHostingEnvironment _env;
        IStyleContract _istyle;

        public StyleController(IHostingEnvironment env, IStyleContract sty)
        {
            _env = env;
            _istyle = sty;
        }

        public ActionResult StyleList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("StyleList " + ex.Message);
            }
        }

        public ActionResult StyleList_Partial(string search)
        {
            try
            {
                return PartialView("_StyleList", _istyle.GetStyleRecord(search).Result);
            }
            catch (Exception ex)
            {
                return Json("StyleList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateStyle()
        {
            try
            {
                _style = new StyleDetails();
                return View(_style);
            }
            catch (Exception ex)
            {
                return Json("CreateStyle " + ex.Message);
            }
        }

        public ActionResult DeleteStyle(int id)
        {
            try
            {
                _istyle.Delete(id);
                return RedirectToAction("StyleList");
            }
            catch (Exception ex)
            {
                return Json("DeleteStyle " + ex.Message);
            }
        }

        public ActionResult EditStyle(int id)
        {
            try
            {
                _style = new StyleDetails();
                _style = _istyle.Get(id).Result;
                return View(_style);
            }
            catch (Exception ex)
            {
                return Json("EditStyle " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateStyle(StyleDetails Style)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _istyle.CheckDuplicate(Style.StyleName).Result;
                    if (duplicate == 0)
                    {
                        Style.EntryDate = DateTime.Now.Date;
                        Style.SessionYear = Helper.Create_Session();
                        Style.UserID = HttpContext.Session.GetInt32("userid").Value;
                        Style.StyleID = _istyle.GetNewStyleId().Result;
                        string result = _istyle.Post(Style).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(Style);
            }
            catch (Exception ex)
            {
                return Json("CreateStyle " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditStyle")]
        public IActionResult EditStyle(StyleDetails Style)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _istyle.Put(Style).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(Style);
            }
            catch (Exception ex)
            {
                return Json("EditStyle " + ex.Message);
            }
        }
    }
}
