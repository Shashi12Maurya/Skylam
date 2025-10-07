using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.ProductSize.Controllers
{
    [AuthLogin]
    [Area("ProductSize")]
    public class ProductSizeController : Controller
    {
        ProductSizeDetails _productsize = new ProductSizeDetails();
        IHostingEnvironment _env;
        IProductSizeContract _iproductsize;

        public ProductSizeController(IHostingEnvironment env, IProductSizeContract productsz)
        {
            _env = env;
            _iproductsize = productsz;
        }

        public ActionResult CreateProductSize()
        {
            try
            {
                _productsize = new ProductSizeDetails();
                return View(_productsize);
            }
            catch (Exception ex)
            {
                return Json("CreateProductSize " + ex.Message);
            }
        }

        public ActionResult ProductSizeList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("ProductSizeList " + ex.Message);
            }
        }

        public ActionResult ProductSizeList_Partial(String search)
        {
            try
            {
                return PartialView("_ProductSizeList", _iproductsize.GetProductSizeList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("ProductSizeList_Partial " + ex.Message);
            }
        }

        public ActionResult EditProductSize(int id)
        {
            try
            {
                _productsize = new ProductSizeDetails();
                _productsize = _iproductsize.Get(id).Result;
                return View(_productsize);
            }
            catch (Exception ex)
            {
                return Json("EditProductSize " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateProductSize(ProductSizeDetails productSZ)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iproductsize.CheckDuplicate(productSZ.ProductSizeName).Result;
                    if (duplicate == 0)
                    {
                        productSZ.Online_Transfer = 0;
                        productSZ.EntryDate = DateTime.Now.Date;
                        productSZ.SessionYear = Helper.Create_Session();
                        productSZ.UserId = HttpContext.Session.GetInt32("userid").Value;
                        productSZ.ProductSizeId = _iproductsize.GetNewProductSizeId().Result;
                        string result = _iproductsize.Post(productSZ).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(productSZ);
            }
            catch (Exception ex)
            {
                return Json("CreateProductSize " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditProductSize")]
        public IActionResult EditProductSize(ProductSizeDetails productSZ)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    productSZ.Online_Transfer = 0;
                    string result = _iproductsize.Put(productSZ).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(productSZ);
            }
            catch (Exception ex)
            {
                return Json("EditProductSize " + ex.Message);
            }
        }

        public ActionResult DeleteProductSize(int id)
        {
            try
            {
                _iproductsize.Delete(id);
                return RedirectToAction("ProductSizeList");
            }
            catch (Exception ex)
            {
                return Json("DeleteProductSize " + ex.Message);
            }
        }

    }
}
