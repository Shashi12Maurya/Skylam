using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace ERP.Web.Areas.ProductUnit.Controllers
{
    [AuthLogin]
    [Area("ProductUnit")]
    public class ProductUnitController : Controller
    {
        ProductUnitDetails _productunit = new ProductUnitDetails();
        IHostingEnvironment _env;
        IProductUnitContract _iproductunit;

        public ProductUnitController(IHostingEnvironment env, IProductUnitContract productunit)
        {
            _env = env;
            _iproductunit = productunit;
        }

        public ActionResult CreateProductUnit()
        {
            try
            {
                _productunit = new ProductUnitDetails();
                return View(_productunit);
            }
            catch (Exception ex)
            {
                return Json("CreateProductUnit " + ex.Message);
            }
        }

        public ActionResult ProductUnitList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("ProductUnitList " + ex.Message);
            }
        }

        public ActionResult ProductUnitList_Partial(String search)
        {
            try
            {
                return PartialView("_ProductUnitList", _iproductunit.GetProductUnitList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("ProductUnitList_Partial " + ex.Message);
            }
        }

        public ActionResult EditProductUnit(int id)
        {
            try
            {
                _productunit = new ProductUnitDetails();
                _productunit = _iproductunit.Get(id).Result;
                return View(_productunit);
            }
            catch (Exception ex)
            {
                return Json("EditProductUnit " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateProductUnit(ProductUnitDetails productunit)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iproductunit.CheckDuplicate(productunit.ProductUName).Result;
                    if (duplicate == 0)
                    {
                       
                        productunit.EntryDate = DateTime.Now.Date;
                        productunit.SessionYear = Helper.Create_Session();
                        productunit.UserId = HttpContext.Session.GetInt32("userid").Value;
                        productunit.ProductUID = _iproductunit.GetNewProductUnitId().Result;
                        string result = _iproductunit.Post(productunit).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(productunit);
            }
            catch (Exception ex)
            {
                return Json("CreateProductUnit " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditProductUnit")]
        public IActionResult EditProductUnit(ProductUnitDetails productunit)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    
                    string result = _iproductunit.Put(productunit).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(productunit);
            }
            catch (Exception ex)
            {
                return Json("EditProductUnit " + ex.Message);
            }
        }

        public ActionResult DeleteProductUnit(int id)
        {
            try
            {
                _iproductunit.Delete(id);
                return RedirectToAction("ProductUnitList");
            }
            catch (Exception ex)
            {
                return Json("DeleteProductUnit " + ex.Message);
            }
        }

    }
}
