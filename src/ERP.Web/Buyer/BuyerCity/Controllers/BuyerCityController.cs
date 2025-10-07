using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.BuyerCity.Models;
using ERP.Web.Areas.City.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.BuyerCity.Controllers
{
    [AuthLogin]
    [Area("BuyerCity")]
    public class BuyerCityController : Controller
    {
        BuyerCityModel _buyercitymodel = new BuyerCityModel();
        IHostingEnvironment _env;
        IBuyerCityContract _ibuyercity;

        public BuyerCityController(IHostingEnvironment env, IBuyerCityContract city)
        {
            _env = env;
            _ibuyercity = city;
        }

        public ActionResult BuyerCityList()
        {
            try
            {
                //if(HttpContext.Session.GetInt32("userid") == null)
                //{
                //    return RedirectToAction("Login","Login", new { Area ="Login"});
                //}
                return View();
            }
            catch (Exception ex)
            {
                return Json("CityList " + ex.Message);
            }
        }

        public ActionResult BuyerCityList_Partial(String search)
        {
            try
            {
                return PartialView("_BuyerCityList", _ibuyercity.GetBuyerCityList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("CityList_Partial " + ex.Message);
            }
        }

        [HttpGet]
        public JsonResult GetBuyerStateList(int id)
        {
            try
            {
                return Json(_ibuyercity.GetBuyerStateList(id).Result);
            }
            catch (Exception ex)
            {
                return Json("GetStateList " + ex.Message);
            }
        }

        public ActionResult CreateBuyerCity()
        {
            try
            {
                _buyercitymodel = new BuyerCityModel();
                _buyercitymodel.BuyerCountryList = Helper.ConvertObjectToSelectList(_ibuyercity.GetBuyerCountryList().Result);
                _buyercitymodel.BuyerStateList = Helper.FillDropDownList_Empty();
                return View(_buyercitymodel);
            }
            catch (Exception ex)
            {
                return Json("CreateCity " + ex.Message);
            }
        }

        public ActionResult EditBuyerCity(int id)
        {
            try
            {
                ViewBuyerCityDetails _vcity = new ViewBuyerCityDetails();
                _vcity = _ibuyercity.Get(id).Result;

                _buyercitymodel = new BuyerCityModel();
                _buyercitymodel.BuyerCountryList = Helper.ConvertObjectToSelectList(_ibuyercity.GetBuyerCountryList().Result);
                _buyercitymodel.BuyerStateList = Helper.ConvertObjectToSelectList(_ibuyercity.GetBuyerStateList(_vcity.BuyerCountryId).Result);

                _buyercitymodel.BuyerCityId = _vcity.BuyerCityId;
                _buyercitymodel.BuyerCityName = _vcity.BuyerCityName;
                _buyercitymodel.BuyerStateId = _vcity.BuyerStateId;
                _buyercitymodel.BuyerCountryId = _vcity.BuyerCountryId;

                return View(_buyercitymodel);
            }
            catch (Exception ex)
            {
                return Json("EditCity " + ex.Message);
            }
        }

        public ActionResult DeleteBuyerCity(int id)
        {
            try
            {
                _ibuyercity.Delete(id);
                return RedirectToAction("CityList");
            }
            catch (Exception ex)
            {
                return Json("DeleteCity " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateBuyerCity(BuyerCityModel citym)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _ibuyercity.CheckDuplicate(citym.BuyerCityName).Result;
                    if (duplicate == 0)
                    {
                        BuyerCityDetails _city = new BuyerCityDetails();
                        _city.EntryDate = DateTime.Now.Date;
                        _city.SessionYear = Helper.Create_Session();
                        _city.UserID = HttpContext.Session.GetInt32("userid").Value;
                        _city.BuyerCityId = _ibuyercity.GetNewBuyerCityId().Result;
                        _city.BuyerCityName = citym.BuyerCityName;
                        _city.BuyerStateId = citym.BuyerStateId;

                        string result = _ibuyercity.Post(_city).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(citym);
            }
            catch (Exception ex)
            {
                return Json("CreateBuyerCity " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditBuyerCity")]
        public IActionResult EditCity(BuyerCityModel citym)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    BuyerCityDetails _city = new BuyerCityDetails();
                    _city.BuyerCityId = citym.BuyerCityId;
                    _city.BuyerCityName = citym.BuyerCityName;
                    _city.BuyerStateId = citym.BuyerStateId;
                    string result = _ibuyercity.Put(_city).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(citym);
            }
            catch (Exception ex)
            {
                return Json("EditCity " + ex.Message);
            }
        }

        public JsonResult RefreshBuyerCountry()
        {
            try
            {
                return Json(_ibuyercity.GetBuyerCountryList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshCountry " + ex.Message);
            }
        }

    }
}
