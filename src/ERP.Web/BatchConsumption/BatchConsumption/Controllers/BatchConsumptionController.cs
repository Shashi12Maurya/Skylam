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
    [Area("BatchConsumption")]
    public class BatchConsumptionController : Controller
    {
        IHostingEnvironment _env;

        private BatchConsumptionModel _oBatchConsumptionModel = new BatchConsumptionModel();
      
        public ActionResult DailyBatchConsumption()
        {
            try
            {
                _oBatchConsumptionModel = new BatchConsumptionModel();
                _oBatchConsumptionModel.DateFrom = DateTime.Now;
                _oBatchConsumptionModel.DateTo = DateTime.Now;
                return View(_oBatchConsumptionModel);
            }
            catch (Exception ex)
            {
                return Json("_oBatchConsumptionModel " + ex.Message);
            }
        }
    }
}
