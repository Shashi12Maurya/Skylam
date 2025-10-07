using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.ProductHSN.Models;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace ERP.Web.Areas.ProductHSN.Controllers
{
    [AuthLogin]
    [Area("ProductHSN")]
    public class ProductHSNController : Controller
    {
        ProductHSNModel _HSNmodel = new ProductHSNModel();
        IHostingEnvironment _env;
        IProductHSNContract _iproductHSN;

        public ProductHSNController(IHostingEnvironment env, IProductHSNContract HSN)
        {
            _env = env;
            _iproductHSN = HSN;
        }
        
        public ActionResult ProductHSNList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json(" ProductHSNList " + ex.Message);
            }
        }

        public ActionResult ProductHSNList_Partial(String  search)
        {
            try
            {
                return PartialView("_ProductHSNList", _iproductHSN.GetProductHSNList(search).Result);
            }
            catch (Exception ex)
            {
                return Json(" ProductHSNList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateProductHSN()
        {
            try
            {
                _HSNmodel = new ProductHSNModel();
                _HSNmodel.ProductTaxList = Helper.ConvertObjectToSelectList(_iproductHSN.GetProductTaxList().Result);
                return View(_HSNmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateProductHSN " + ex.Message);
            }
        }

        public ActionResult EditProductHSN(int id)
        {
            try
            {
                ViewProductHSNDetails _vHSN = new ViewProductHSNDetails();
                _vHSN = _iproductHSN.Get(id).Result;

                _HSNmodel = new ProductHSNModel();
                _HSNmodel.ProductTaxList = Helper.ConvertObjectToSelectList(_iproductHSN.GetProductTaxList().Result);

                _HSNmodel.ProductHSNId = _vHSN.ProductHSNId;
                _HSNmodel.ProductTaxId = _vHSN.ProductTaxId;
                _HSNmodel.ProductHSNCode = _vHSN.ProductHSNCode;
                _HSNmodel.Remark = _vHSN.Remark;

                return View(_HSNmodel);
            }
            catch (Exception ex)
            {
                return Json("EditProductHSN " + ex.Message);
            }
        }

        public ActionResult DeleteProductHSN(int id)
        {
            try
            {
                _iproductHSN.Delete(id);
                return RedirectToAction("ProductHSNList");
            }
            catch (Exception ex)
            {
                return Json("DeleteProductHSN " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateProductHSN(ProductHSNModel HSN)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iproductHSN.CheckDuplicate(HSN.ProductHSNCode).Result;
                    if (duplicate == 0)
                    {

                        ProductHSNDetails _HSNMapping = new ProductHSNDetails();
                        _HSNMapping.ProductHSNId = _iproductHSN.GetNewProductHSNId ().Result;
                        _HSNMapping.ProductTaxId = HSN.ProductTaxId;
                        _HSNMapping.ProductHSNCode = HSN.ProductHSNCode;
                        _HSNMapping.Remark  = HSN.Remark;
                        string result = _iproductHSN.Post(_HSNMapping).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(HSN);
            }
            catch (Exception ex)
            {
                return Json("CreateProductHSN " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditProductHSN")]
        public IActionResult EditProductHSNMapping(ProductHSNModel HSN)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ProductHSNDetails _HSNMapping = new ProductHSNDetails();
                    _HSNMapping.ProductHSNId = HSN.ProductHSNId;
                    _HSNMapping.ProductTaxId = HSN.ProductTaxId;
                    _HSNMapping.ProductHSNCode = HSN.ProductHSNCode;
                    _HSNMapping.Remark  = HSN.Remark;
                    string result = _iproductHSN.Put(_HSNMapping).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(HSN);
            }
            catch (Exception ex)
            {
                return Json("EditProductHSNMapping " + ex.Message);
            }
        }

        public JsonResult RefreshProductTax()
        { 
            try
            {
                return Json(_iproductHSN.GetProductTaxList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshProductTex " + ex.Message);
            }
        }

    }
}
