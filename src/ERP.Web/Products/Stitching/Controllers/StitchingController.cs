using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Trimming.Controllers
{
    [AuthLogin]
    [Area("Stitching")]
    public class StitchingController : Controller
    {
        StitchingDetails _stitching = new StitchingDetails();
        IHostingEnvironment _env;
        IStitchingContract _istitching;

        public StitchingController(IHostingEnvironment env, IStitchingContract stitch)
        {
            _env = env;
            _istitching = stitch;
        }

        public ActionResult StitchingList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("StitchingList " + ex.Message);
            }
        }

        public ActionResult StitchingList_Partial(String search)
        {
            try
            {
                return PartialView("_StitchingList", _istitching.GetStitchingList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("StitchingList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateStitching()
        {
            try
            {
                _stitching = new StitchingDetails();
                return View(_stitching);
            }
            catch (Exception ex)
            {
                return Json("CreateStitching " + ex.Message);
            }
        }

        public ActionResult DeleteStitching(int id)
        {
            try
            {
                _istitching.Delete(id);
                return RedirectToAction("StitchingList");
            }
            catch (Exception ex)
            {
                return Json("DeleteStitching " + ex.Message);
            }
        }

        public ActionResult EditStitching(int id)
        {
            try
            {
                _stitching = new StitchingDetails();
                _stitching = _istitching.Get(id).Result;
                return View(_stitching);
            }
            catch (Exception ex)
            {
                return Json("EditStitching " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateStitching(StitchingDetails Stitch)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _istitching.CheckDuplicate(Stitch.StitchingName).Result;
                    if (duplicate == 0)
                    {
                        Stitch.EntryDate = DateTime.Now.Date;
                        Stitch.SessionYear = Helper.Create_Session();
                        Stitch.UserID = HttpContext.Session.GetInt32("userid").Value;
                        Stitch.StitchingId = _istitching.GetNewStitchingId().Result;
                        string result = _istitching.Post(Stitch).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(Stitch);
            }
            catch (Exception ex)
            {
                return Json("CreateStitching " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditStitching")]
        public IActionResult EditStitching(StitchingDetails Stitch)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _istitching.Put(Stitch).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(Stitch);
            }
            catch (Exception ex)
            {
                return Json("EditStitching " + ex.Message);
            }
        }

    }
}
