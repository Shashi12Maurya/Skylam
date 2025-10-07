using System;
using System.IO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using System.Collections.Generic;
using Microsoft.AspNetCore.Routing;

namespace ERP.Web.Areas.ProductTax.Controllers
{
    [AuthLogin]
    [Area("ProductTax")]
    public class ProductTaxController : Controller
    {
        ProductTaxDetails _tax = new ProductTaxDetails();
        IHostingEnvironment _env;
        IProductTaxContract _iproducttax;

        public ProductTaxController(IHostingEnvironment env, IProductTaxContract tax)
        {
            _env = env;
            _iproducttax = tax;
        }

        public ActionResult ProductTaxList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("ProductTaxList " + ex.Message);
            }
        }

        public ActionResult ProductTaxList_Partial(String search)
        {
            try
            {
                return PartialView("_ProductTaxList", _iproducttax.GetProductTaxList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("ProductTaxList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateProductTax()
        {
            try
            {
                _tax = new ProductTaxDetails();
                return View(_tax);
            }
            catch (Exception ex)
            {
                return Json("CreateProductTax " + ex.Message);
            }
        }

        public ActionResult DeleteProductTax(int id)
        {
            try
            {
                _iproducttax.Delete(id);
                return RedirectToAction("ProductTaxList");
            }
            catch (Exception ex)
            {
                return Json("DeleteProductTax " + ex.Message);
            }
        }

        public ActionResult EditProductTax(int id)
        {
            try
            {
                _tax = new ProductTaxDetails();
                _tax = _iproducttax.Get(id).Result;
                return View(_tax);
            }
            catch (Exception ex)
            {
                return Json("EditProductTax " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateProductTax(ProductTaxDetails Tax)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iproducttax.CheckDuplicate(Tax.ProductTaxFullName).Result;
                    if (duplicate == 0)
                    { 
                        Tax.EntryDate = DateTime.Now.Date;
                        Tax.SessionYear = Helper.Create_Session();
                        Tax.UserId = HttpContext.Session.GetInt32("userid").Value;
                        Tax.ProductTaxId = _iproducttax.GetNewProductTaxId().Result;
                        string result = _iproducttax.Post(Tax).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }

                }
                return View(Tax);
            }
            catch (Exception ex)
            {
                return Json("CreateProductTax " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditProductTax")]
        public IActionResult EditProductTax(ProductTaxDetails Tax)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iproducttax.Put(Tax).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(Tax);
            }
            catch (Exception ex)
            {
                return Json("EditProductTax " + ex.Message);
            }
        }
    }
}
