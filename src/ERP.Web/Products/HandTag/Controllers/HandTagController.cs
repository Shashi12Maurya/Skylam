using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.HandTag.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.HandTag.Controllers
{
    [AuthLogin]
    [Area("HandTag")]
    public class HandTagController : Controller
    {
        HandTagModel _handtagmodel = new HandTagModel();
        IHostingEnvironment _env;
        IHandTagContract _ihandtagcon;
        public HandTagController(IHostingEnvironment env, IHandTagContract IHTC)
        {
            _env = env;
            _ihandtagcon = IHTC;
        }

        public ActionResult CreateHandTag()
        {
            try
            {
                _handtagmodel = new HandTagModel();
                _handtagmodel.BuyerList = Helper.ConvertObjectToSelectList(_ihandtagcon.BuyerList().Result);
                return View(_handtagmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateHandTag " + ex.Message);
            }
        }

        public ActionResult HandTagList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("HandTagList " + ex.Message);
            }
        }

        public ActionResult HandTagList_Partial(String search)
        {
            try
            {
                return PartialView("_HandTagList", _ihandtagcon.GetHandTagDetailsList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("HandTagList_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateHandTag(HandTagModel HTM)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    HandTagDetails _HandTag = new HandTagDetails();
                    //int duplicate = 0;
                    //duplicate = _ihandtagcon.CheckDuplicate(HTM.HandTagName , HTM.BuyerId).Result;
                    //if (duplicate == 0)
                    //{
                    _HandTag.HandTagID = _ihandtagcon.GetNewHandTagId().Result;
                    _HandTag.HandTagName = HTM.HandTagName;
                    _HandTag.BuyerId = HTM.BuyerId;
                    _HandTag.Description = HTM.Description;
                    _HandTag.SessionYear = Helper.Create_Session();
                    _HandTag.UserID = HttpContext.Session.GetInt32("userid").Value;
                    _HandTag.EntryDate = DateTime.Now.Date;
                    string result = _ihandtagcon.Post(_HandTag).Result;
                    ModelState.Clear();
                    return Ok(result);
                    //}
                    //else
                    //{
                    //    return BadRequest("1");
                    //}
                }
                return View(HTM);
            }
            catch (Exception ex)
            {
                return Json("CreateHandTag " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditHandTag")]
        public IActionResult EditHandTag(HandTagModel CL)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    HandTagDetails _HandTag = new HandTagDetails();
                    _HandTag.HandTagID = CL.HandTagID;
                    _HandTag.BuyerId = CL.BuyerId;
                    _HandTag.Description = CL.Description;
                    _HandTag.HandTagName = CL.HandTagName;
                    string result = _ihandtagcon.Put(_HandTag).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(CL);
            }
            catch (Exception ex)
            {
                return Json("EditHandTag " + ex.Message);
            }
        }

        public ActionResult EditHandTag(int id)
        {
            try
            {
                HandTagDetails _handtag = new HandTagDetails();
                _handtag = _ihandtagcon.Get(id).Result;

                _handtagmodel = new Models.HandTagModel();
                _handtagmodel.BuyerList = Helper.ConvertObjectToSelectList(_ihandtagcon.BuyerList().Result);
                _handtagmodel.HandTagID = _handtag.HandTagID;
                _handtagmodel.BuyerId = _handtag.BuyerId;
                _handtagmodel.HandTagName = _handtag.HandTagName;
                _handtagmodel.Description = _handtag.Description;
                return View(_handtagmodel);
            }
            catch (Exception ex)
            {
                return Json("EditHandTag " + ex.Message);
            }
        }

        public ActionResult DeleteHandTag(int id)
        {
            try
            {
                _ihandtagcon.Delete(id);
                return RedirectToAction("HandTagList");
            }
            catch (Exception ex)
            {
                return Json("DeleteHandTag " + ex.Message);
            }
        }
    }
}
