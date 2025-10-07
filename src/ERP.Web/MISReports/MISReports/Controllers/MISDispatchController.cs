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
    public class MISDispatchController : Controller
    {
        IHostingEnvironment _env;
        IMISDispatchContract _imisdispatch;

        private MISReportsModel _oMISReportsModel = new MISReportsModel();
        public MISDispatchController(IHostingEnvironment env, IMISDispatchContract contracts)
        {
            _env = env;
            _imisdispatch = contracts;

        }
        public ActionResult MISDispatchList()
        {
            try
            {
                _oMISReportsModel = new MISReportsModel();
                _oMISReportsModel.BuyerList = Helper.ConvertObjectToSelectList(_imisdispatch.GetBuyerList().Result);

                _oMISReportsModel.DispatchCompleteDateFrom = DateTime.Now;
                _oMISReportsModel.DispatchCompleteDateTo = DateTime.Now;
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

                var result = _imisdispatch.LoadData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
        public ActionResult DispatchSummaryDateWise()
        {
            try
            {
                _oMISReportsModel = new MISReportsModel();
                _oMISReportsModel.BuyerList = Helper.ConvertObjectToSelectList(_imisdispatch.GetBuyerList().Result);
                _oMISReportsModel.DateFrom = DateTime.Now;
                _oMISReportsModel.DateTo = DateTime.Now;
                return View(_oMISReportsModel);
            }
            catch (Exception ex)
            {
                return Json("DispatchSummaryDateWise " + ex.Message);
            }
        }
    }
}
