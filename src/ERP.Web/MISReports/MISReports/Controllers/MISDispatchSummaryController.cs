using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Dispatch.Models;
using ERP.Web.Areas.Models;
using ERP.Web.Areas.POPDispatch.Models;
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
using System.Threading.Tasks;

namespace ERP.Web
{
    [AuthLogin]
    [Area("MISReports")]
    public class MISDispatchSummaryController : Controller
    {
        IHostingEnvironment _env;
        IMISDispatchSummaryContract _imisdispatchsummary;

        private MISReportsModel _oMISReportsModel = new MISReportsModel();
        public MISDispatchSummaryController(IHostingEnvironment env, IMISDispatchSummaryContract contracts)
        {
            _env = env;
            _imisdispatchsummary = contracts;

        }
        public ActionResult MISDispatchSummaryDateBuyerWiseList()
        {
            try
            {
                _oMISReportsModel = new MISReportsModel();
                _oMISReportsModel.BuyerList = Helper.ConvertObjectToSelectList(_imisdispatchsummary.GetBuyerList().Result);

                _oMISReportsModel.CreateDateFrom = DateTime.Now;
                _oMISReportsModel.CreateDateTo = DateTime.Now;
                return View(_oMISReportsModel);
            }
            catch (Exception ex)
            {
                return Json("ProductOpStockList" + ex.Message);
            }
        }

        public async Task<IActionResult> DispatchDateAndBuyerWise(MISSearch _osearch)
        {
            var data = await _imisdispatchsummary.GetDispatchDateBuyerWise(_osearch);
            return PartialView("_DispatchBuyerWisePivot", data); // or View(data)
        }


    }
}
