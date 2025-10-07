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
    [Area("ProductAgeing")]
    public class ProductAgeingController : Controller
    {
        ProductAgeingModel _ProductAgeingModel = new ProductAgeingModel();
        IHostingEnvironment _env;
        IProductAgeingContract  _iProductAgeing;
       

        public ProductAgeingController(IHostingEnvironment env, IProductAgeingContract product)
        {
            _env = env;
            _iProductAgeing = product;
           
        }

        public ActionResult ProductAgeingList()
        {
            try
            {
                ProductAgeingModel _ProductAgeingModel = new ProductAgeingModel();
                _ProductAgeingModel.ProductList = Helper.ConvertObjectToSelectList(_iProductAgeing.GetProductList().Result);
                return View(_ProductAgeingModel);
            }
            catch (Exception ex)
            {
                return Json("ProductAgeingList " + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadData(ProductAgeingSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iProductAgeing.LoadData(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
              
                return Json("ProductList_Partial " + ex.Message);
            }
        }
        

    }
}
