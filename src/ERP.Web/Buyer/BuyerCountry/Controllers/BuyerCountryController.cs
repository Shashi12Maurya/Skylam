using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Trimming.Controllers
{
    [AuthLogin]
    [Area("BuyerCountry")]
    public class BuyerCountryController : Controller
    {
        BuyerCountryDetails _buyercountry = new BuyerCountryDetails();
        IHostingEnvironment _env;
        IBuyerCountryContract _ibuyercountry;

        public BuyerCountryController(IHostingEnvironment env, IBuyerCountryContract buyercountry)
        {
            _env = env;
            _ibuyercountry = buyercountry;
        }

        public ActionResult BuyerCountryList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("BuyerCountryList " + ex.Message);
            }
        }

        public ActionResult BuyerCountryList_Partial(String search)
        {
            try
            {
                return PartialView("_BuyerCountryList", _ibuyercountry.GetBuyerCountryList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("BuyerCountryList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateBuyerCountry()
        {
            try
            {
                _buyercountry = new BuyerCountryDetails();
                return View(_buyercountry);
            }
            catch (Exception ex)
            {
                return Json("CreateBuyerCountry " + ex.Message);
            }
        }

        public ActionResult DeleteBuyerCountry(int id)
        {
            try
            {
                _ibuyercountry.Delete(id);
                return RedirectToAction("BuyerCountryList");
            }
            catch (Exception ex)
            {
                return Json("DeleteBuyerCountry " + ex.Message);
            }
        }

        public ActionResult EditBuyerCountry(int id)
        {
            try
            {
                _buyercountry = new BuyerCountryDetails();
                _buyercountry = _ibuyercountry.Get(id).Result;
                return View(_buyercountry);
            }
            catch (Exception ex)
            {
                return Json("EditBuyerCountry " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateBuyerCountry(BuyerCountryDetails BuyerCountry)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _ibuyercountry.CheckDuplicate(BuyerCountry.BuyerCountryName).Result;
                    if (duplicate == 0)
                    {
                        BuyerCountry.EntryDate = DateTime.Now.Date;
                        BuyerCountry.SessionYear = Helper.Create_Session();
                        BuyerCountry.UserID = HttpContext.Session.GetInt32("userid").Value;
                        BuyerCountry.BuyerCountryId = _ibuyercountry.GetNewBuyerCountryId().Result;
                        string result = _ibuyercountry.Post(BuyerCountry).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }

                }
                return View(BuyerCountry);
            }
            catch (Exception ex)
            {
                return Json("CreateBuyerCountry " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditBuyerCountry")]
        public IActionResult EditBuyerCountry(BuyerCountryDetails BuyerCountry)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _ibuyercountry.Put(BuyerCountry).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(BuyerCountry);
            }
            catch (Exception ex)
            {
                return Json("EditBuyerCountry " + ex.Message);
            }
        }
    }
}
