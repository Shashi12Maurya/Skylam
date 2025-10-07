using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Department.Controllers
{
    [AuthLogin]
    [Area("ProductStatus")]
    public class ProductStatusController : Controller
    {
        ProductStatus _oProductStatus = new ProductStatus();
        IHostingEnvironment _env;
        IProductStatusContract _iProductStatus;

        public ProductStatusController(IHostingEnvironment env, IProductStatusContract un)
        {
            _env = env;
            _iProductStatus = un;
        }

        public ActionResult ProductStatusList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("ProductStatusList " + ex.Message);
            }
        }

        public ActionResult ProductStatusList_Partial(String search)
        {
            try
            {
                return PartialView("_ProductStatusList", _iProductStatus.GetProductStatusList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("ProductStatusList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateProductStatus()
        {
            try
            {
                _oProductStatus = new ProductStatus();
                return View(_oProductStatus);
            }
            catch (Exception ex)
            {
                return Json("CreateProductStatus " + ex.Message);
            }
        }

        public ActionResult DeleteProductStatus(int id)
        {
            try
            {
                _iProductStatus.Delete(id);
                return RedirectToAction("ProductStatusList");
            }
            catch (Exception ex)
            {
                return Json("DeleteProductStatus " + ex.Message);
            }
        }

        public ActionResult EditProductStatus(int id)
        {
            try
            {
                _oProductStatus = new ProductStatus();
                _oProductStatus = _iProductStatus.Get(id).Result;
                return View(_oProductStatus);
            }
            catch (Exception ex)
            {
                return Json("EditProductStatus " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateProductStatus(ProductStatus _oProductStatus)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iProductStatus.CheckDuplicate(_oProductStatus.ProductStatusName).Result;
                    if (duplicate == 0)
                    {
                        _oProductStatus.EntryDate = DateTime.Now.Date;
                        _oProductStatus.SessionYear = Helper.Create_Session();
                        _oProductStatus.UserId = HttpContext.Session.GetInt32("userid").Value;
                       
                        string result = _iProductStatus.Post(_oProductStatus).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(_oProductStatus);
            }
            catch (Exception ex)
            {
                return Json("CreateDepartment " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditProductStatus")]
        public IActionResult EditProductStatus(ProductStatus _oProductStatus)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iProductStatus.Put(_oProductStatus).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(_oProductStatus);
            }
            catch (Exception ex)
            {
                return Json("EditProductStatus " + ex.Message);
            }
        }
    }
}
