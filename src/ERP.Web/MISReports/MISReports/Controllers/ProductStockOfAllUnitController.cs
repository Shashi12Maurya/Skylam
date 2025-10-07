using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;
using System.Linq;

namespace ERP.Web
{
    [AuthLogin]
    [Area("MISReports")]
    public class ProductStockOfAllUnitController : Controller
    {
        IHostingEnvironment _env;
        IProductStockOfAllUnitContract _icontracts;
        MISReportsModel _oMISReportsModel = new MISReportsModel();
        public ProductStockOfAllUnitController(IHostingEnvironment env, IProductStockOfAllUnitContract contracts)
        {
            _env = env;
            _icontracts = contracts;

        }
        public ActionResult ProductStockOfAllUnit()
        {
            try
            {
                _oMISReportsModel = new MISReportsModel();
                _oMISReportsModel.ProductList = Helper.FillDropDownList_Empty();
                _oMISReportsModel.GradeCodeList = Helper.ConvertObjectToSelectList(_icontracts.GetGradeCodeList().Result);
                _oMISReportsModel.CategoryList = Helper.ConvertObjectToSelectList(_icontracts.GetProCategoryList().Result) ;
                _oMISReportsModel.SubCategoryList = Helper.ConvertObjectToSelectList(_icontracts.GetAllProSubCategoryList().Result);
                _oMISReportsModel.ProductStatusList = Helper.ConvertObjectToSelectList(_icontracts.GetProductStatusList().Result);
                _oMISReportsModel.BrandList = Helper.ConvertObjectToSelectList(_icontracts.GetBrandList().Result);
                _oMISReportsModel.FinishList = Helper.ConvertObjectToSelectList(_icontracts.GetFinishList().Result);
                _oMISReportsModel.ThicknessList = Helper.ConvertObjectToSelectList(_icontracts.GetThicknessList().Result);
                _oMISReportsModel.StockList = Helper.FillDropDownList_StockList();
                _oMISReportsModel.Stock = 3;
                _oMISReportsModel.ItemCodeList = Helper.ConvertObjectToSelectList(_icontracts.GetItemCodeList().Result);
                _oMISReportsModel.MasterFinishList = Helper.ConvertObjectToSelectList(_icontracts.GetMasterFinishList().Result);
                _oMISReportsModel.AllUnitList = Helper.ConvertObjectToSelectList(_icontracts.GetAllUnitName().Result);
                _oMISReportsModel.AsOnDate = DateTime.Now;
                _oMISReportsModel.GradeCode = "A";
                return View(_oMISReportsModel);
            }
            catch (Exception ex)
            {
                return Json("ProductStockOfAllUnit" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadProductStockOfAllUnit(MISSearch _osearch)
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

                var result = _icontracts.LoadProductStockOfAllUnit(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
    }
}
