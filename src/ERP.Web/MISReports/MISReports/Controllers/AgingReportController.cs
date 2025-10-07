using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Models;
using ERP.Web.Areas.Product.Models;
using ERP.Web.Areas.ProductOpeningStock.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;

namespace ERP.Web
{
    [AuthLogin]
    [Area("MISReports")]
    public class AgingReportController : Controller
    {
        IHostingEnvironment _env;
        IAgingReportContract _iaging;

        private MISReportsModel _oMISReportsModel = new MISReportsModel();
        public AgingReportController(IHostingEnvironment env, IAgingReportContract contracts)
        {
            _env = env;
            _iaging = contracts;

        }

        public ActionResult AgingList()
        {
            try
            {
                _oMISReportsModel = new MISReportsModel();
                _oMISReportsModel.FinishList = Helper.ConvertObjectToSelectList(_iaging.GetFinishList().Result);
                _oMISReportsModel.ProductList = Helper.FillDropDownList_Empty();
                _oMISReportsModel.GradeCodeList = Helper.ConvertObjectToSelectList(_iaging.GetGradeCodeList().Result);
                _oMISReportsModel.CategoryList = Helper.ConvertObjectToSelectList(_iaging.GetProCategoryList().Result);
                _oMISReportsModel.SubCategoryList = Helper.ConvertObjectToSelectList(_iaging.GetAllProSubCategoryList().Result);

                _oMISReportsModel.CreateDateFrom = DateTime.Now;
                _oMISReportsModel.CreateDateTo = DateTime.Now;
                _oMISReportsModel.ItemCodeList = Helper.ConvertObjectToSelectList(_iaging.GetItemCodeList().Result);
                return View(_oMISReportsModel);
            }
            catch (Exception ex)
            {
                return Json("ProductOpStockList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadData(MISSearch _osearch)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _osearch.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _osearch.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _osearch.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _osearch.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _osearch.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _osearch.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iaging.LoadData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
        public JsonResult GetProductCodesByItemCode(string itemcode)
        {
            try
            {
                return Json(_iaging.GetProductCodesByItemCode(itemcode).Result);
            }
            catch (Exception ex)
            {
                return Json("GetFItemCodeList " + ex.Message);
            }
        }

    }
}
