using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace ERP.Web.Areas.ProductColor.Controllers
{
    [AuthLogin]
    [Area("ProductColor")]
    public class ProductColorController : Controller
    {
        ProductColorDetails _productcolor = new ProductColorDetails();
        IHostingEnvironment _env;
        IProductColorContract _iproductcolor;

        public ProductColorController(IHostingEnvironment env, IProductColorContract productcolor)
        {
            _env = env;
            _iproductcolor = productcolor;
        }

        public ActionResult CreateProductColor()
        {
            try
            {
                _productcolor = new ProductColorDetails();
                return View(_productcolor);
            }
            catch (Exception ex)
            {
                return Json("CreateProductColor " + ex.Message);
            }
        }

        public ActionResult ProductColorList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("ProductColorList " + ex.Message);
            }
        }

        public ActionResult ProductColorList_Partial(String search)
        {
            try
            {
                return PartialView("_ProductColorList", _iproductcolor.GetProductColorList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("ProductColorList_Partial " + ex.Message);
            }
        }

        public ActionResult EditProductColor(int id)
        {
            try
            {
                _productcolor = new ProductColorDetails();
                _productcolor = _iproductcolor.Get(id).Result;
                return View(_productcolor);
            }
            catch (Exception ex)
            {
                return Json("EditProductColor " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateProductColor(ProductColorDetails productcolor)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iproductcolor.CheckDuplicate(productcolor.ProductColorName).Result;
                    if (duplicate == 0)
                    {
                        productcolor.Online_Transfer = 0;
                        productcolor.EntryDate = DateTime.Now.Date;
                        productcolor.SessionYear = Helper.Create_Session();
                        productcolor.UserId = HttpContext.Session.GetInt32("userid").Value;
                        productcolor.ProductColorID = _iproductcolor.GetNewProductColorId().Result;
                        string result = _iproductcolor.Post(productcolor).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(productcolor);
            }
            catch (Exception ex)
            {
                return Json("CreateProductColor " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditProductColor")]
        public IActionResult EditProductColor(ProductColorDetails productcolor)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    productcolor.Online_Transfer = 0;
                    string result = _iproductcolor.Put(productcolor).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(productcolor);
            }
            catch (Exception ex)
            {
                return Json("EditProductColor " + ex.Message);
            }
        }

        public ActionResult DeleteProductColor(int id)
        {
            try
            {
                _iproductcolor.Delete(id);
                return RedirectToAction("ProductColorList");
            }
            catch (Exception ex)
            {
                return Json("DeleteProductColor " + ex.Message);
            }
        }

    }
}
