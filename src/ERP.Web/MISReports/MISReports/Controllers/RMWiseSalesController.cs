using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Models;
using ERP.Web.Areas.Product.Models;
using ERP.Web.Areas.RMWiseSales.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;

namespace ERP.Web
{
    [AuthLogin]
    [Area("MISReports")]
    public class RMWiseSalesController : Controller
    {
        IHostingEnvironment _env;
        IRMWiseSalesContract _icontracts;

        private MISReportsModel _oMISReportsModel = new MISReportsModel();
        public RMWiseSalesController(IHostingEnvironment env, IRMWiseSalesContract contracts)
        {
            _env = env;
            _icontracts = contracts;

        }
        public ActionResult RMWiseSalesReport()
        {
            try
            {
                RMWiseSalesModel _oRmWiseModel = new RMWiseSalesModel();
                _oRmWiseModel.OrderdateFrom = DateTime.Now.Date;
                _oRmWiseModel.OrderDateTo = DateTime.Now.Date;
                _oRmWiseModel.DeliveryDateFrom = DateTime.Now.Date;
                _oRmWiseModel.DeliveryDateTo = DateTime.Now.Date;
                _oRmWiseModel.PartyList = Helper.ConvertObjectToSelectList(_icontracts.GetBuyerNameList().Result);
                _oRmWiseModel.FactoryList = Helper.ConvertObjectToSelectList(_icontracts.GetFactoryList().Result);
                _oRmWiseModel.SalesMenList = Helper.ConvertObjectToSelectList(_icontracts.GetSalesMenList().Result);
                _oRmWiseModel.DispatchStatusList = Helper.FillDropDownList_DispatchStatusList();
                _oRmWiseModel.DispatchStatusId = 3;//3 for all
                return View(_oRmWiseModel);
            }
            catch (Exception ex)
            {
                return Json("SaleOrderList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadRMWiseSalesReport(MISSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _icontracts.LoadRMWiseSalesReport(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }
        public ActionResult LoadSalesMenMonthlyData()
        {
            try
            {
                List<ViewSalesMenMonthly> _oViewPackDetails = _icontracts.GetSalesMenMonthly().Result;
                return PartialView("_SalesMenMonthlyDetails", _oViewPackDetails);
            }
            catch (Exception ex)
            {
                return Json(new { message = "LoadSalesMenMonthlyData " + ex.Message });
            }
        }
    }
}
