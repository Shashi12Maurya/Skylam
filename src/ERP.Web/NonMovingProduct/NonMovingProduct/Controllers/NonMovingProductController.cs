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
using ERP.Web.Areas.GRN.Models;
using ERP.Web.Areas.NonMovingProduct.Models;

namespace ERP.Web.Areas.NonMovingProduct.Controllers
{
    [AuthLogin]
    [Area("NonMovingProduct")]
    public class NonMovingProductController : Controller
    {
        NonMovingProductModel _oNonMovingProductModel = new NonMovingProductModel();
        IHostingEnvironment _env;
        IDispatchContract _idispatch;

        public NonMovingProductController(IHostingEnvironment env, IDispatchContract dispatch)
        {
            _env = env;
            _idispatch = dispatch;
        }

        public ActionResult NonMovingProductReport()
        {
            try
            {
                _oNonMovingProductModel = new NonMovingProductModel();
               
                return View(_oNonMovingProductModel);
            }
            catch (Exception ex)
            {
                return Json("NonMovingProductReport" + ex.Message);
            }
        }

   
    }
}
