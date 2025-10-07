using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business;
using ERP.Business.Contracts;
using ERP.Business.Store;
using ERP.Domain.Entities;
using ERP.Web.Areas.Models;
using FastMember;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Routing;
using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Web.Area.Controllers
{
    [AuthLogin]
    [Area("ProductBrandChange")]
    public class ProductBrandChangeController : Controller
    {
        ProductBrandChangeModel _productmodel = new ProductBrandChangeModel();
        IHostingEnvironment _env;
        IPrductBrandChangeContract _iPrductBrandChange;
       
        public ProductBrandChangeController(IHostingEnvironment env, IPrductBrandChangeContract product)
        {
            _env = env;
            _iPrductBrandChange = product;           
        }

        public ActionResult CreateProductBrandeChange()
        {
            try
            {
                ProductBrandChangeModel _oProductBrandChangeModel = new ProductBrandChangeModel();
                _oProductBrandChangeModel.ProductList = Helper.ConvertObjectToSelectList(_iPrductBrandChange.GetProductList().Result);
                _oProductBrandChangeModel.ProductBrandList = Helper.ConvertObjectToSelectList(_iPrductBrandChange.GetProductBrandList().Result);
                _oProductBrandChangeModel.GradeCodeList = Helper.ConvertObjectToSelectList(_iPrductBrandChange.GetGradeCodeList().Result);
                _oProductBrandChangeModel.QRCode = "-";
                return View(_oProductBrandChangeModel);
            }
            catch (Exception ex)
            {
                return Json("CreateProductBrandeChange " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateProductBrandeChange(ProductBrandChangeModel _oProductBrandChangeModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ProductBrandChange _oProductBrandChange = new ProductBrandChange();
                    _oProductBrandChange.SessionYear = Helper.Create_Session();
                    _oProductBrandChange.UserId = HttpContext.Session.GetInt32("userid").Value;
                    _oProductBrandChange.EntryDate = DateTime.Now;
                    _oProductBrandChange.FromProductId = _oProductBrandChangeModel.FromProductId;
                    _oProductBrandChange.ToProductId = _oProductBrandChangeModel.ToProductId;
                    _oProductBrandChange.NumberOfSheet = _oProductBrandChangeModel.NumberOfSheet;
                    _oProductBrandChange.GradeCode = _oProductBrandChangeModel.GradeCode;
                    _oProductBrandChange.QRCode = _oProductBrandChangeModel.QRCode;
                    _oProductBrandChange.IsQRScan = 0;
                    string result = _iPrductBrandChange.Post(_oProductBrandChange).Result;
                    ModelState.Clear();
                    return Ok(result);

                }
                return View();
            }
            catch (Exception ex)
            {
                return Json("CreateProductBrandeChange " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveBrandChangeByQR([FromBody] ProductBrandChangeModel _oProductBrandChangeModel)
        {
            try
            {
                    ProductBrandChange _oProductBrandChange = new ProductBrandChange();
                    _oProductBrandChange.SessionYear = Helper.Create_Session();
                    _oProductBrandChange.UserId = HttpContext.Session.GetInt32("userid").Value;
                    _oProductBrandChange.EntryDate = DateTime.Now;
                    _oProductBrandChange.FromProductId = _oProductBrandChangeModel.FromProductId;
                    _oProductBrandChange.ToProductId = _oProductBrandChangeModel.ToProductId;
                    _oProductBrandChange.NumberOfSheet = _oProductBrandChangeModel.NumberOfSheet;
                    _oProductBrandChange.GradeCode = _oProductBrandChangeModel.GradeCode;
                    _oProductBrandChange.QRCode = _oProductBrandChangeModel.QRCode;
                    _oProductBrandChange.IsQRScan = 1;
                    string result = _iPrductBrandChange.PostBrandChangeByQR(_oProductBrandChange).Result;
                   return Json(result);
            }
            catch (Exception ex)
            {
                return Json("CreateProductBrandeChange " + ex.Message);
            }
        }
        public ActionResult CreateBrandChangeByQR()
        {
            try
            {
                ProductBrandChangeModel _oProductBrandChangeModel = new ProductBrandChangeModel();
                _oProductBrandChangeModel.ProductBrandList = Helper.FillDropDownList_Empty(); //Helper.ConvertObjectToSelectList(_iPrductBrandChange.GetProductBrandList().Result);
                _oProductBrandChangeModel.BrandList = Helper.ConvertObjectToSelectList(_iPrductBrandChange.GetBrandList().Result);
                return View(_oProductBrandChangeModel);
            }
            catch (Exception ex)
            {
                return Json("CreateBrandChangeByQR" + ex.Message);
            }
        }
        public JsonResult GetProductCodesByBrand(long brandid)
        {
            try
            {
                return Json(_iPrductBrandChange.GetProductCodesByBrand(brandid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProductCodesByBrand " + ex.Message);
            }
        }
        //[HttpPost]
        //public IActionResult CreateProductBrandeChange(ProductBrandChangeModel _oProductBrandChangeModel)
        //{
        //    try
        //    {
        //        if (ModelState.IsValid)
        //        {
        //            int duplicate = 0;
        //            duplicate = _iPrductBrandChange.CheckDuplicate(_oProductBrandChangeModel.NumberOfSheet).Result;
        //            if (duplicate == 0)
        //            {

        //                ProductBrandChange _oProductBrandChange = new ProductBrandChange();

        //                _oProductBrandChange.SessionYear = Helper.Create_Session();
        //                _oProductBrandChange.UserId = HttpContext.Session.GetInt32("userid").Value;
        //                _oProductBrandChange.EntryDate = DateTime.Now.Date;

        //                _oProductBrandChange.FromProductId = _oProductBrandChangeModel.FromProductId;
        //                _oProductBrandChange.ToProductId = _oProductBrandChangeModel.ToProductId;
        //                _oProductBrandChange.NumberOfSheet = _oProductBrandChangeModel.NumberOfSheet;
        //                _oProductBrandChange.GradeCode = _oProductBrandChangeModel.GradeCode;

        //                string result = _iPrductBrandChange.Post(_oProductBrandChange).Result;
        //                ModelState.Clear();
        //                return Ok(result);
        //            }
        //            else
        //            {
        //                return BadRequest("1");
        //            }
        //        }
        //        return View();
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("CreateProductBrandeChange " + ex.Message);
        //    }
        //}
        public ActionResult ProductBrandeChangeList()
        {
            try
            {
                ProductBrandChangeModel _oProductBrandChangeModel = new ProductBrandChangeModel();
                _oProductBrandChangeModel.GradeCodeList = Helper.ConvertObjectToSelectList(_iPrductBrandChange.GetGradeCodeList().Result);

                _oProductBrandChangeModel.ProductList = Helper.ConvertObjectToSelectList(_iPrductBrandChange.GetProductList().Result);
                _oProductBrandChangeModel.ProductBrandList = Helper.ConvertObjectToSelectList(_iPrductBrandChange.GetProductBrandList().Result);
                _oProductBrandChangeModel.UserList = Helper.ConvertObjectToSelectList(_iPrductBrandChange.GetUserList().Result);
                _oProductBrandChangeModel.EntryDateFrom = DateTime.Now.Date;
                _oProductBrandChangeModel.EntryDateTo = DateTime.Now.Date;
                return View(_oProductBrandChangeModel);
            }
            catch (Exception ex)
            {
                return Json("ProductBrandeChangeList " + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadData(ProductBrandChangeSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iPrductBrandChange.LoadData(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                //return Json(new { recordsFiltered = 0, recordsTotal = 0, data = "" });
                return Json("ProductList_Partial " + ex.Message);
            }
        }
        public ActionResult DeleteProductBrandChnage(int id)
        {
            try
            {
                _iPrductBrandChange.Delete(id);
                return RedirectToAction("ProductBrandeChangeList");
            }
            catch (Exception ex)
            {
                return Json("DeleteProductBrandChnage " + ex.Message);
            }
        }

        [HttpGet]
        public IActionResult ProductBrandChangeDetails(long FitemId, string GradeCode)
        {
            try
            {
                var result = _iPrductBrandChange.GetProductBrandChangeDetails(FitemId, GradeCode).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { Error = "An error occurred: " + ex.Message });
            }
        }

    }
}
