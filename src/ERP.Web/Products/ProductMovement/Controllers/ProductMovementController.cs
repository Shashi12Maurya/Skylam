using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.OpeningStock.Models;
using ERP.Web.Areas.Dispatch.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERP.Web.Areas.PO.Models;
using MySqlX.XDevAPI.Common;
using ERP.Web.Areas.ProductOpeningStock.Models;
using ERP.Web.Areas.ProductionPlan.Models;
using System.Diagnostics.Contracts;

namespace ERP.Web.Areas.Dispatch.Controllers
{
    [AuthLogin]
    [Area("ProductMovement")]
    public class ProductMovementController : Controller
    {
		ProductMovementModel _oProductMovementModel = new ProductMovementModel();
        IHostingEnvironment _env;
		IProductMovementContract _iproductmovement;

        public ProductMovementController(IHostingEnvironment env, IProductMovementContract product)
        {
            _env = env;
			_iproductmovement = product;
        }

        public ActionResult ProductMovementList()
        {
            try
            {
				_oProductMovementModel = new ProductMovementModel();
                			
				_oProductMovementModel.DispatchCompleteDateFrom = DateTime.Now;
				_oProductMovementModel.DispatchCompleteDateTo = DateTime.Now;
				_oProductMovementModel.ProductList = Helper.ConvertObjectToSelectList(_iproductmovement.GetProductList().Result);
				_oProductMovementModel.ItemCodeList = Helper.ConvertObjectToSelectList(_iproductmovement.GetItemCodeList().Result);
                _oProductMovementModel.CategoryList = Helper.ConvertObjectToSelectList(_iproductmovement.GetProCategoryList().Result);
                _oProductMovementModel.SubCategoryList = Helper.ConvertObjectToSelectList(_iproductmovement.GetAllProSubCategoryList().Result);
                _oProductMovementModel.NoOfArticles = 10;
                _oProductMovementModel.NoOfPastDays = 90;
                return View(_oProductMovementModel);
            }
            catch (Exception ex)
            {
                return Json("ProductOpStockList" + ex.Message);
            }
        }
        //[HttpPost]
        //public ActionResult LoadProductMovementData(ProductMovementSearch _osearch)
        //{
        //    AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
        //    try
        //    {
        //        _osearch.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
        //        _osearch.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
        //        _osearch.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
        //        _osearch.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
        //        _osearch.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
        //        _osearch.searchValue = Request.Form["search[value]"].FirstOrDefault();
        //        var result = _iproductmovement.LoadData(_osearch).Result;
        //        return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(" " + ex.Message);
        //    }
        //}

        //public ActionResult ProductMovementList_Partial(ProductMovementSearch _Obj)
        //{
        //    try
        //    {
        //        List<ViewProductMovement> _lstRMConsumptionDetail = _iproductmovement.LoadData(_Obj).Result;
        //        return View("_ProductMovementList", _lstRMConsumptionDetail);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("_ProductMovementList" + ex.Message);
        //    }
        //}
        
        public ActionResult ProductMovementList_Partial(ProductMovementSearch _Obj)
        {
            try
            {
                List<ArticleMovementDto> _lstRMConsumptionDetail = _iproductmovement.LoadData(_Obj).Result;
                return View("_ProductMovementList", _lstRMConsumptionDetail);
            }
            catch (Exception ex)
            {
                return Json("_ProductMovementList" + ex.Message);
            }
        }

        //public ActionResult ProductSlowMovementList_Partial(ProductMovementSearch _Obj)
        //{
        //    try
        //    {
        //        List<ViewProductMovement> _lstRMConsumptionDetail = _iproductmovement.LoadData(_Obj).Result;
        //        return View("_ProductSlowMovementList", _lstRMConsumptionDetail);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("_ProductSlowMovementList" + ex.Message);
        //    }
        //}
    }
}
