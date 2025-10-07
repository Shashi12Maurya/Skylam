using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.IssuedBy.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.IssuedBy.Controllers
{
    [AuthLogin]
    [Area("IssuedBy")]
    public class IssuedByController : Controller
    {
        IssuedByModel _issuedbymodel = new IssuedByModel();
        IHostingEnvironment _env;
        IIssuedByContract _iissuedby;

        public IssuedByController(IHostingEnvironment env, IIssuedByContract issuedby)
        {
            _env = env;
            _iissuedby = issuedby;
        }

        public ActionResult IssuedByList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("IssuedByList " + ex.Message);
            }
        }

        public ActionResult IssuedByList_Partial(String search)
        {
            try
            {
                return PartialView("_IssuedByList", _iissuedby.GetIssuedByList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("IssuedByList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateIssuedBy()
        {
            try
            {
                _issuedbymodel = new IssuedByModel();
                _issuedbymodel.BuyerList = Helper.ConvertObjectToSelectList(_iissuedby.GetBuyerList().Result);
                return View(_issuedbymodel);
            }
            catch (Exception ex)
            {
                return Json("CreateIssuedBy " + ex.Message);
            }
        }

        public ActionResult EditIssuedBy(int id)
        {
            try
            {
                IssuedByDetails _issuedby = new IssuedByDetails();
                _issuedby = _iissuedby.Get(id).Result;

                _issuedbymodel = new IssuedByModel();
                _issuedbymodel.BuyerList = Helper.ConvertObjectToSelectList(_iissuedby.GetBuyerList().Result);

                _issuedbymodel.IssuedById = _issuedby.IssuedById;
                _issuedbymodel.IssuedByName = _issuedby.IssuedByName;
                _issuedbymodel.IssuedByDesc = _issuedby.IssuedByDesc;
                _issuedbymodel.BuyerId = _issuedby.BuyerId;

                return View(_issuedbymodel);
            }
            catch (Exception ex)
            {
                return Json("EditIssuedBy " + ex.Message);
            }
        }

        public ActionResult DeleteIssuedBy(int id)
        {
            try
            {
                _iissuedby.Delete(id);
                return RedirectToAction("IssuedByList");
            }
            catch (Exception ex)
            {
                return Json("DeleteIssuedBy " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateIssuedBy(IssuedByModel issuedbym)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    //int duplicate = 0;
                    //duplicate = _iissuedby.CheckDuplicate(issuedbym.IssuedByName).Result;
                    //if (duplicate == 0)
                    //{
                    IssuedByDetails _issuedby = new IssuedByDetails();
                    _issuedby.EntryDate = DateTime.Now.Date;
                    _issuedby.SessionYear = Helper.Create_Session();
                    _issuedby.UserId = HttpContext.Session.GetInt32("userid").Value;
                    _issuedby.IssuedById = _iissuedby.GetNewIssuedById().Result;
                    _issuedby.IssuedByName = issuedbym.IssuedByName;
                    _issuedby.IssuedByDesc = issuedbym.IssuedByDesc;
                    _issuedby.BuyerId = issuedbym.BuyerId;

                    string result = _iissuedby.Post(_issuedby).Result;
                    ModelState.Clear();
                    return Ok(result);
                    //}
                    //else
                    //{
                    //    return BadRequest("1");
                    //}
                }
                return View(issuedbym);
            }
            catch (Exception ex)
            {
                return Json("CreateIssuedBy " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditIssuedBy")]
        public IActionResult EditIssuedBy(IssuedByModel issuedbym)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    IssuedByDetails _issuedby = new IssuedByDetails();
                    _issuedby.IssuedById = issuedbym.IssuedById;
                    _issuedby.IssuedByName = issuedbym.IssuedByName;
                    _issuedby.IssuedByDesc = issuedbym.IssuedByDesc;
                    _issuedby.BuyerId = issuedbym.BuyerId;

                    string result = _iissuedby.Put(_issuedby).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(issuedbym);
            }
            catch (Exception ex)
            {
                return Json("EditIssuedBy " + ex.Message);
            }
        }

    }
}
