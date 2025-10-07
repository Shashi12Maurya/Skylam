using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business;
using ERP.Business.Contracts;
using ERP.Business.Store;
using ERP.Domain.Entities;
//using ERP.Web.Areas.Component.Models;
using ERP.Web.Areas.Issue.Models;
using ERP.Web.Areas.Product.Models;
using ERP.Web.Areas.ProductLedger.Models;
using FastMember;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Web.Areas.ProductLedger.Controllers
{
    [AuthLogin]
    [Area("ProductLedger")]
    public class ProductLedgerController : Controller
    {
        ProductLedgerModel _productmodel = new ProductLedgerModel();
        IHostingEnvironment _env;
        IProductLedgerContract _iproduct;

        public ProductLedgerController(IHostingEnvironment env, IProductLedgerContract product)
        {
            _env = env;
            _iproduct = product;
        }


        public ActionResult ProductLedger()
        {
            try
            {
                ProductModel _oProductModel = new ProductModel();
                _oProductModel.ProductList = Helper.ConvertObjectToSelectList(_iproduct.GetProductList().Result);
                _oProductModel.CreateDateFrom = DateTime.Now;
                _oProductModel.CreateDateTo = DateTime.Now;
                return View(_oProductModel);
            }
            catch (Exception ex)
            {
                return Json("ProductLedger" + ex.Message);
            }
        }

        public ActionResult ProductLedger_Partial(ProductLedgerSearch _search)
        {
            try
            {
                List<ProductLedgerView> _lisProductLedgerView = new List<ProductLedgerView>();
                _lisProductLedgerView = _iproduct.GetViewProductLedger(_search).Result;
                return View("_ProductLedger", _lisProductLedgerView);
            }
            catch (Exception ex)
            {
                return Json("ProductLedger_Partial " + ex.Message);
            }
        }


    }
}
