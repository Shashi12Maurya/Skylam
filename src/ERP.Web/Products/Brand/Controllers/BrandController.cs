using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Brand.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;

namespace ERP.Web.Areas.Brand.Controllers
{
    [AuthLogin]
    [Area("Brand")]
    public class BrandController : Controller
    {
        BrandModel _brandmodel = new BrandModel();
        IHostingEnvironment _env;
        IBrandContract _ibrand;

        public BrandController(IHostingEnvironment env, IBrandContract brand)
        {
            _env = env;
            _ibrand = brand;
        }

        public ActionResult BrandList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("BrandList " + ex.Message);
            }
        }

        public ActionResult BrandList_Partial(String search)
        {
            try
            {
                return PartialView("_BrandList", _ibrand.GetBrandList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("BrandList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateBrand()
        {
            try
            {
                _brandmodel = new BrandModel();
                _brandmodel.BuyerList = Helper.ConvertObjectToSelectList(_ibrand.GetBuyerList().Result);
                return View(_brandmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateBrand " + ex.Message);
            }
        }

        public ActionResult EditBrand(int id)
        {
            try
            {
                BrandDetails _brand = new BrandDetails();
                _brand = _ibrand.Get(id).Result;

                _brandmodel = new BrandModel();
                //_brandmodel.BuyerList = Helper.ConvertObjectToSelectList(_ibrand.GetBuyerList().Result);
                _brandmodel.BrandId = _brand.BrandId;
                _brandmodel.BrandName = _brand.BrandName;
                _brandmodel.BrandDesc = _brand.BrandDesc;
                _brandmodel.BuyerId = 0;// _brand.BuyerId;
                return View(_brandmodel);
            }
            catch (Exception ex)
            {
                return Json("EditBrand " + ex.Message);
            }
        }

        public ActionResult DeleteBrand(int id)
        {
            try
            {
                _ibrand.Delete(id);
                return RedirectToAction("BrandList");
            }
            catch (Exception ex)
            {
                return Json("DeleteBrand " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateBrand(BrandModel brandm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    //int duplicate = 0;
                    //duplicate = _ibrand.CheckDuplicate(brandm.BrandName).Result;
                    //if (duplicate == 0)
                    //{
                    BrandDetails _brand = new BrandDetails();
                    _brand.EntryDate = DateTime.Now.Date;
                    _brand.SessionYear = Helper.Create_Session();
                    _brand.UserId = HttpContext.Session.GetInt32("userid").Value;
                    _brand.BrandId = _ibrand.GetNewBrandId().Result;
                    _brand.BrandName = brandm.BrandName;
                    _brand.BrandDesc = brandm.BrandDesc;
                    _brand.BuyerId = 0;// brandm.BuyerId;

                    string result = _ibrand.Post(_brand).Result;
                    ModelState.Clear();
                    return Ok(result);
                    //}
                    //else
                    //{
                    //    return BadRequest("1");
                    //}
                }
                return View(brandm);
            }
            catch (Exception ex)
            {
                return Json("CreateBrand " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditBrand")]
        public IActionResult EditBrand(BrandModel brandm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    BrandDetails _brand = new BrandDetails();
                    _brand.BrandId = brandm.BrandId;
                    _brand.BrandName = brandm.BrandName;
                    _brand.BrandDesc = brandm.BrandDesc;
                    _brand.BuyerId = 0;// brandm.BuyerId;

                    string result = _ibrand.Put(_brand).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(brandm);
            }
            catch (Exception ex)
            {
                return Json("EditBrand " + ex.Message);
            }
        }

    }
}
