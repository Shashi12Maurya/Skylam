using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Department.Controllers
{
    [AuthLogin]
    [Area("ErrorCode")]
    public class ErrorCodeController : Controller
    {
		ErrorCodeDetails _ErrorCode = new ErrorCodeDetails();
        IHostingEnvironment _env;
		IErrorCodeContract _iErrorCode;

        public ErrorCodeController(IHostingEnvironment env, IErrorCodeContract un)
        {
            _env = env;
			_iErrorCode = un;
        }

        public ActionResult ErrorCodeList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("ErrorCodeList " + ex.Message);
            }
        }

        public ActionResult ErrorCodeList_Partial(String search)
        {
            try
            {
                return PartialView("_ErrorCodeListt", _iErrorCode.GetErrorCodeList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("ErrorCodeList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateErrorCode()
        {
			try
            {
				_ErrorCode = new ErrorCodeDetails();
                return View(_ErrorCode);
            }
            catch (Exception ex)
            {
                return Json("CreateDepartment " + ex.Message);
            }
        }

   

        [HttpPost]
        public IActionResult CreateErrorCode(ErrorCodeDetails _oErrorCodeDetails)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iErrorCode.CheckDuplicate(_oErrorCodeDetails.ErrorCode).Result;
                    if (duplicate == 0)
                    {
						_oErrorCodeDetails.EntryDate = DateTime.Now.Date;
						_oErrorCodeDetails.SessionYear = Helper.Create_Session();
						_oErrorCodeDetails.UserId = HttpContext.Session.GetInt32("userid").Value;
                        //DD.DepartmentID = _iDepartment.GetNewDepartmentId().Result;
                        string result = _iErrorCode.Post(_oErrorCodeDetails).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(_oErrorCodeDetails);
            }
            catch (Exception ex)
            {
                return Json("CreateErrorCode " + ex.Message);
            }
        }
        public ActionResult DeleteErrorCode(int id)
        {
            try
            {
				_iErrorCode.Delete(id);
                return RedirectToAction("ErrorCodeList");
            }
            catch (Exception ex)
            {
                return Json("DeleteErrorCode " + ex.Message);
            }
        }

        public ActionResult EditErrorCode(int id)
        {
            try
            {
				_ErrorCode = new ErrorCodeDetails();
				_ErrorCode = _iErrorCode.Get(id).Result;
                return View(_ErrorCode);
            }
            catch (Exception ex)
            {
                return Json("EditErrorCode " + ex.Message);
            }
        }
        [HttpPost, ActionName("EditErrorCode")]
        public IActionResult EditErrorCode(ErrorCodeDetails _oErrorCodeDetails)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iErrorCode.Put(_oErrorCodeDetails).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(_oErrorCodeDetails);
            }
            catch (Exception ex)
            {
                return Json("EditErrorCode " + ex.Message);
            }
        }
    }
}
