using ERP.Business.Contracts.PR;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.ExtraIssueReason.Controllers
{
    [AuthLogin]
    [Area("ExtraIssueReason")]
    public class ExtraIssueReasonController : Controller
    {
        TblExtraIssueReason _tblExtraIssueReason = new TblExtraIssueReason();
        IHostingEnvironment _env;
        IExtraIssueReasonontract _iExtraIssueReason;

        public ExtraIssueReasonController(IHostingEnvironment env, IExtraIssueReasonontract un)
        {
            _env = env;
            _iExtraIssueReason = un;
        }

        public ActionResult ExtraIssueReasonList()
        {
            try
            {
                _tblExtraIssueReason = new TblExtraIssueReason();
                return View(_tblExtraIssueReason);
            }
            catch (Exception ex)
            {
                return Json("ExtraIssueReasonList " + ex.Message);
            }
        }

        public ActionResult ExtraIssueReasonList_Partial(String search)
        {
            try
            {
                return PartialView("_IssueReasonList", _iExtraIssueReason.GetExtraIssueReasonList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("ExtraIssueReasonList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateExtraIssueReason()
        {
            try
            {
                _tblExtraIssueReason = new TblExtraIssueReason();
                return View(_tblExtraIssueReason);
            }
            catch (Exception ex)
            {
                return Json("CreateExtraIssueReason " + ex.Message);
            }
        }

        public ActionResult DeleteExtraIssueReason(int id)
        {
            try
            {
                _iExtraIssueReason.Delete(id);
                return RedirectToAction("ExtraIssueReasonList");
            }
            catch (Exception ex)
            {
                return Json("DeleteExtraIssueReason " + ex.Message);
            }
        }

        public ActionResult EditExtraIssueReason(int id)
        {
            try
            {
                _tblExtraIssueReason = new TblExtraIssueReason();
                _tblExtraIssueReason = _iExtraIssueReason.Get(id).Result;
                return View(_tblExtraIssueReason);
            }
            catch (Exception ex)
            {
                return Json("EditExtraIssueReason " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateExtraIssueReason(TblExtraIssueReason extraissuereason)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iExtraIssueReason.CheckDuplicate(extraissuereason.ExtraIssueReasonName).Result;
                    if (duplicate == 0)
                    {
                        extraissuereason.EntryDate = DateTime.Now.Date;
                        extraissuereason.SessionYear = Helper.Create_Session();
                        extraissuereason.UserId = HttpContext.Session.GetInt32("userid").Value;
                        extraissuereason.ExtraIssueReasonId = 0;
                        string result = _iExtraIssueReason.Post(extraissuereason).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(extraissuereason);
            }
            catch (Exception ex)
            {
                return Json("CreateExtraIssueReason " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditExtraIssueReason")]
        public IActionResult EditExtraIssueReason(TblExtraIssueReason extraissuereason)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iExtraIssueReason.Put(extraissuereason).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(extraissuereason);
            }
            catch (Exception ex)
            {
                return Json("EditExtraIssueReason " + ex.Message);
            }
        }
    }
}
