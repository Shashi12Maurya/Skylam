using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace ERP.Web.Areas.Shift.Controllers
{
    [AuthLogin]
    [Area("Shift")]
    public class ShiftController : Controller
    {
        ShiftDetails _shift = new ShiftDetails();
        IHostingEnvironment _env;
        IShiftContract _ishift;

        public ShiftController(IHostingEnvironment env, IShiftContract sft)
        {
            _env = env;
            _ishift = sft;
        }

        public ActionResult ShiftList()
        {
            try
            {
                return View();
                //return Json("Hello Shift");
            }
            catch (Exception ex)
            {
                return Json("List " + ex.Message);
            }
        }

        public ActionResult ShiftList_Partial(string search)
        {
            List<ShiftDetails> _lstShiftDetails = new List<ShiftDetails>();
            try
            {
                _lstShiftDetails = _ishift.GetShiftList(search).Result;
            }
            catch (Exception ex)
            {
                //return Json("ShiftList_Partial " + ex.Message);
            }
            return PartialView("_ShiftList", _lstShiftDetails);
        }

        public ActionResult CreateShift()
        {
            try
            {
                _shift = new ShiftDetails();
                return View(_shift);
            }
            catch (Exception ex)
            {
                return Json("CreateShift " + ex.Message);
            }
        }

        public ActionResult DeleteShift(int id)
        {
            try
            {
                _ishift.Delete(id);
                return RedirectToAction("ShiftList");
            }
            catch (Exception ex)
            {
                return Json("DeleteShift " + ex.Message);
            }
        }

        public ActionResult EditShift(int id)
        {
            try
            {
                _shift = new ShiftDetails();
                _shift = _ishift.Get(id).Result;
                return View(_shift);
            }
            catch (Exception ex)
            {
                return Json("EditShift " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateShift(ShiftDetails UN)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _ishift.CheckDuplicate(UN.ShiftName).Result;
                    if (duplicate == 0)
                    {
                        UN.EntryDate = DateTime.Now.Date;
                        UN.SessionYear = Helper.Create_Session();
                        UN.UserId = HttpContext.Session.GetInt32("userid").Value;
                        UN.ShiftId = _ishift.GetNewShiftId().Result;
                        string result = _ishift.Post(UN).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(UN);
            }
            catch (Exception ex)
            {
                return Json("CreateShift " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditShift")]
        public IActionResult EditShift(ShiftDetails UN)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _ishift.Put(UN).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(UN);
            }
            catch (Exception ex)
            {
                return Json("EditShift " + ex.Message);
            }
        }
    }
}
