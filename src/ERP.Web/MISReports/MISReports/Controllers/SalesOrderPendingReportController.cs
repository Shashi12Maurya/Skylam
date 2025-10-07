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
    public class SalesOrderPendingReportController : Controller
    {
        IHostingEnvironment _env;
        ISalesOrderPendingReportContract _icontract;

        private MISReportsModel _oMISReportsModel = new MISReportsModel();
        public SalesOrderPendingReportController(IHostingEnvironment env, ISalesOrderPendingReportContract contracts)
        {
            _env = env;
            _icontract = contracts;
        }

        public ActionResult SalesOrderPendingReport()
        {
            try
            {
                _oMISReportsModel = new MISReportsModel();
                _oMISReportsModel.BuyerList = Helper.ConvertObjectToSelectList(_icontract.GetBuyerList().Result);
                _oMISReportsModel.OrderNoList = Helper.ConvertObjectToSelectList(_icontract.GetOrderNoList().Result);
                _oMISReportsModel.BrandList = Helper.ConvertObjectToSelectList(_icontract.GetBrandList().Result);
                _oMISReportsModel.FinishList = Helper.ConvertObjectToSelectList(_icontract.GetFinishList().Result);
                _oMISReportsModel.EmployeeList = Helper.ConvertObjectToSelectList(_icontract.GetSalesMenList().Result);
                _oMISReportsModel.CreateDateTo = DateTime.Now.Date;
                _oMISReportsModel.CreateDateFrom = DateTime.Now.Date;
                return View(_oMISReportsModel);
            }
            catch (Exception ex)
            {
                return Json("SalesOrderPendingReport" + ex.Message);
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

                var result = _icontract.LoadData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }

    }
}