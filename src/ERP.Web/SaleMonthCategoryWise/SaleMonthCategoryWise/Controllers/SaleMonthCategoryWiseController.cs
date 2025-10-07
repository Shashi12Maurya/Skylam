using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business;
using ERP.Business.Contracts;
using ERP.Business.Store;
using ERP.Domain.Entities;
//using ERP.Web.Areas.Component.Models;
using ERP.Web.Areas.Issue.Models;
using ERP.Web.Areas.Product.Models;
using ERP.Web;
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
using ERP.Web.Areas.RM.Models;

namespace ERP.Web
{
    [AuthLogin]
    [Area("SaleMonthCategoryWise")]
    public class SaleMonthCategoryWiseController : Controller
    {
        SaleMonthCategoryWiseModel _oSaleMonthCategoryWiseModel = new SaleMonthCategoryWiseModel();
        IHostingEnvironment _env;
        ISaleMonthCategoryWiseContract _iSaleMonthCategoryWise;


        public SaleMonthCategoryWiseController(IHostingEnvironment env, ISaleMonthCategoryWiseContract SaleMonthWise)
        {
            _env = env;
            _iSaleMonthCategoryWise = SaleMonthWise;
        }



        public ActionResult SaleMonthCategoryWiseList()
        {
            try
            {
                _oSaleMonthCategoryWiseModel = new SaleMonthCategoryWiseModel();
               
                _oSaleMonthCategoryWiseModel.FitemCategoryList = Helper.ConvertObjectToSelectList(_iSaleMonthCategoryWise.GetProCategoryList().Result);
                _oSaleMonthCategoryWiseModel.FitemSubCategoryList = Helper.FillDropDownList_Empty();
                _oSaleMonthCategoryWiseModel.MonthList = Helper.ConvertObjectToSelectList(_iSaleMonthCategoryWise.GetMonthList().Result);
                _oSaleMonthCategoryWiseModel.YearList = Helper.ConvertObjectToSelectList_WithText(_iSaleMonthCategoryWise.GetYearList().Result);
                _oSaleMonthCategoryWiseModel.Year = 2025;
                _oSaleMonthCategoryWiseModel.MonthId = 1;


                return View(_oSaleMonthCategoryWiseModel);
            }
            catch (Exception ex)
            {
                return Json("ProductIssueToSampleList " + ex.Message);
            }
        }

		//[HttpPost]
		//public ActionResult LoadData(SaleMonthWiseSearch _Obj)
		//{
		//    try
		//    {
		//        _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
		//        _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
		//        _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
		//        _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
		//        _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
		//        _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

		//        var result = _iSaleMonthCategoryWise.LoadData(_Obj).Result;
		//        return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
		//    }
		//    catch (Exception ex)
		//    {
		//        return Json(new { recordsFiltered = 0, recordsTotal = 0, data = "" });

		//    }
		//}
		public ActionResult SaleMonthCategoryWise_Partial(SaleMonthWiseSearch so)
		{
			try
			{
				List<ViewSaleMonthCategoryWise> _lViewSaleMonthCategoryWisel = _iSaleMonthCategoryWise.GetSaleMonthCategoryWiseList(so).Result;
				return PartialView("_SaleMonthCategoryWiseList", _lViewSaleMonthCategoryWisel);
			}
			catch (Exception ex)
			{
				return Json("SaleMonthCategoryWise_Partial " + ex.Message);
			}
		}

        public ActionResult SaleMonthList_Partial(SaleMonthWiseSearch sm)
        {
            try
            {
                List<ViewSaleMonthCategoryWise> _lViewSaleMonthCategoryWisel = _iSaleMonthCategoryWise.GetSaleMonthList(sm).Result;
                return PartialView("_SaleMonthList", _lViewSaleMonthCategoryWisel);
            }
            catch (Exception ex)
            {
                return Json("SaleMonthCategoryList_Partial " + ex.Message);
            }
        }
		[HttpGet]
		public JsonResult GetSubCategoryList(long catid)
		{
			try
			{
				return Json(_iSaleMonthCategoryWise.GetProSubCategoryList(catid).Result);
			}
			catch (Exception ex)
			{
				return Json("GetSubCategoryList " + ex.Message);
			}
		}
	}
}
