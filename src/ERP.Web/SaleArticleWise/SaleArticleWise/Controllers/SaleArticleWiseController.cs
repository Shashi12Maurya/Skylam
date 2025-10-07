using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.OpeningStock.Models;
using ERP.Web.Areas.SaleArticleWise.Models;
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
using ERP.Web.Areas.Dispatch.Models;

namespace ERP.Web.Areas.SaleArticleWise.Controllers
{
    [AuthLogin]
    [Area("SaleArticleWise")]
    public class SaleArticleWiseController : Controller
    {
        SaleArticleWiseModel _oSaleArticleWiseModel = new SaleArticleWiseModel();
        IHostingEnvironment _env;
        ISaleArticleWiseContract _isaleArticleWise;

        public SaleArticleWiseController(IHostingEnvironment env, ISaleArticleWiseContract saleArticleWise)
        {
            _env = env;
            _isaleArticleWise = saleArticleWise;
        }


        public ActionResult SaleReportArticleWise()
        {
            try
            {
                _oSaleArticleWiseModel = new SaleArticleWiseModel();
                _oSaleArticleWiseModel.CategoryList = Helper.ConvertObjectToSelectList(_isaleArticleWise.GetProCategoryList().Result);
                _oSaleArticleWiseModel.SubCategoryList = Helper.ConvertObjectToSelectList(_isaleArticleWise.GetAllProSubCategoryList().Result);
                _oSaleArticleWiseModel.PartyList = Helper.ConvertObjectToSelectList(_isaleArticleWise.GetBuyerList().Result);
                _oSaleArticleWiseModel.MonthList = Helper.ConvertObjectToSelectList(_isaleArticleWise.GetMonthList().Result);
                _oSaleArticleWiseModel.YearList = Helper.ConvertObjectToSelectList_WithText(_isaleArticleWise.GetYearList().Result);

                return View(_oSaleArticleWiseModel);
            }
            catch (Exception ex)
            {
                return Json("SaleArticleWise" + ex.Message);
            }
        }

       
    }
}
