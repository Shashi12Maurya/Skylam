using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Gender.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;

namespace ERP.Web.Areas.Gender.Controllers
{
    [AuthLogin]
    [Area("Gender")]
    public class GenderController : Controller
    {
        GenderModel _gendermodel = new GenderModel();
        IHostingEnvironment _env;
        IGenderContract _igender;

        public GenderController(IHostingEnvironment env, IGenderContract gender)
        {
            _env = env;
            _igender = gender;
        }

        public ActionResult GenderList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("GenderList " + ex.Message);
            }
        }

        public ActionResult GenderList_Partial(String search)
        {
            try
            {
                return PartialView("_GenderList", _igender.GetGenderList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("GenderList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateGender()
        {
            try
            {
                _gendermodel = new GenderModel();
                //_gendermodel.BuyerList = Helper.ConvertObjectToSelectList(_igender.GetBuyerList().Result);
                return View(_gendermodel);
            }
            catch (Exception ex)
            {
                return Json("CreateGender " + ex.Message);
            }
        }

        public ActionResult EditGender(int id)
        {
            try
            {
                GenderDetails _gender = new GenderDetails();
                _gender = _igender.Get(id).Result;

                _gendermodel = new GenderModel();
                //_gendermodel.BuyerList = Helper.ConvertObjectToSelectList(_igender.GetBuyerList().Result);

                _gendermodel.GenderId = _gender.GenderId;
                _gendermodel.GenderName = _gender.GenderName;
                _gendermodel.GenderDesc = _gender.GenderDesc;

                return View(_gendermodel);
            }
            catch (Exception ex)
            {
                return Json("EditGender " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateGender(GenderModel genderm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _igender.CheckDuplicate(genderm.GenderName).Result;
                    if (duplicate == 0)
                    {
                        GenderDetails _gender = new GenderDetails();
                        _gender.EntryDate = DateTime.Now.Date;
                        _gender.SessionYear = Helper.Create_Session();
                        _gender.UserId = HttpContext.Session.GetInt32("userid").Value;
                        _gender.GenderId = _igender.GetNewGenderId().Result;
                        _gender.GenderName = genderm.GenderName;
                        _gender.GenderDesc = genderm.GenderDesc;
                        //_gender.BuyerId = genderm.BuyerId;

                        string result = _igender.Post(_gender).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(genderm);
            }
            catch (Exception ex)
            {
                return Json("CreateGender " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditGender")]
        public IActionResult EditGender(GenderModel genderm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    GenderDetails _gender = new GenderDetails();
                    _gender.GenderId = genderm.GenderId;
                    _gender.GenderName = genderm.GenderName;
                    _gender.GenderDesc = genderm.GenderDesc;
                    //_gender.BuyerId = genderm.BuyerId;

                    string result = _igender.Put(_gender).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(genderm);
            }
            catch (Exception ex)
            {
                return Json("EditGender " + ex.Message);
            }
        }

        public ActionResult DeleteGender(int id)
        {
            try
            {
                _igender.Delete(id);
                return RedirectToAction("GenderList");
            }
            catch (Exception ex)
            {
                return Json("DeleteGender " + ex.Message);
            }
        }

    }
}
