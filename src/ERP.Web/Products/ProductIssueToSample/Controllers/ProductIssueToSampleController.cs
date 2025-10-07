using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business;
using ERP.Business.Contracts;
using ERP.Business.Store;
using ERP.Domain.Entities;
//using ERP.Web.Areas.Component.Models;
using ERP.Web.Areas.Issue.Models;
using ERP.Web.Areas.Product.Models;
using ERP.Web.Areas.ProductCategory.Models;
using ERP.Web.Areas.ProductOpeningStock.Models;
using ERP.Web.Areas.ProductSubCategory.Models;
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

namespace ERP.Web.Areas.Product.Controllers
{
    [AuthLogin]
    [Area("ProductIssueToSample")]
    public class ProductIssueToSampleController : Controller
    {
        ProductIssueToSampleModel _oProductIssueToSample = new ProductIssueToSampleModel();
       IHostingEnvironment _env;
        IProductIssueToSampleContract _iProductIssueToSample;
       

        public ProductIssueToSampleController(IHostingEnvironment env, IProductIssueToSampleContract product)
        {
            _env = env;
            _iProductIssueToSample = product;
           
        }

        public ActionResult CreateProductIssueToSample()
        {
            try
            {
                ProductIssueToSampleModel _oProductIssueToSample = new ProductIssueToSampleModel();
                _oProductIssueToSample.Quantity = 1;
                return View(_oProductIssueToSample);
            }
            catch (Exception ex)
            {
                return Json("CreateProductIssueToSample " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult SaveProductIssueToSample([FromBody] TblProductIssuetToSample _oTblProductIssuetToSample)
        {
            try
            {
                _oTblProductIssuetToSample.SessionYear = Helper.Create_Session();
                _oTblProductIssuetToSample.UserId = HttpContext.Session.GetInt32("userid").Value;
                _oTblProductIssuetToSample.EntryDate = DateTime.Now.Date;
                _oTblProductIssuetToSample.ProductIssuetToSampleDate = DateTime.Now.Date;
                string result = _iProductIssueToSample.Post(_oTblProductIssuetToSample).Result;
                return Ok(result);


            }
            catch (Exception ex)
            {
                return Json("CreateProductIssueToSample " + ex.Message);
            }
        }

        public ActionResult ProductIssueToSampleList()
        {
            try
            {
                ProductIssueToSampleModel _oProductIssueToSample = new ProductIssueToSampleModel();
                _oProductIssueToSample.ProductList = Helper.ConvertObjectToSelectList(_iProductIssueToSample.GetProductList().Result);
                _oProductIssueToSample.IssueTypeList = Helper.FillDropDownList_ProductIssueTypeList();
                _oProductIssueToSample.ProductIssuetToSampleDateFrom = DateTime.Now.Date;
                _oProductIssueToSample.ProductIssuetToSampleDateTo = DateTime.Now.Date;
                return View(_oProductIssueToSample);
            }
            catch (Exception ex)
            {
                return Json("ProductIssueToSampleList " + ex.Message);
            }
        }


        [HttpPost]
        public ActionResult LoadData(ProductIssuesToSampleSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iProductIssueToSample.LoadData(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {

                return Json("ProductList_Partial " + ex.Message);
            }
        }
        public ActionResult DeleteProductIssueToSample(int id)
        {
            try
            {
                _iProductIssueToSample.Delete(id);
                return RedirectToAction("ProductIssueToSampleList");
            }
            catch (Exception ex)
            {
                return Json("DeleteProductIssueToSample " + ex.Message);
            }
        }


    }
}
