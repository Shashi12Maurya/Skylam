using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.RMMinMaxLevel.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace ERP.Web.Areas.RMMinMaxLevel.Controllers
{
    [AuthLogin]
    [Area("RMMinMaxLevel")]
    public class RMMinMaxLevelController : Controller
    {
        RMMinMaxLevelModel _oRMMinMaxLevelModel = new RMMinMaxLevelModel();
        IHostingEnvironment _env;
        IRMMinMaxLevelContract _icontract;

        public RMMinMaxLevelController(IHostingEnvironment env, IRMMinMaxLevelContract contract)
        {
            _env = env;
            _icontract = contract;
        }

        public ActionResult RMMinimumLevelReport()
        {
            try
            {
                _oRMMinMaxLevelModel = new RMMinMaxLevelModel();
                _oRMMinMaxLevelModel.RMCategoryList = Helper.ConvertObjectToSelectList(_icontract.GetCategoryList().Result);
                _oRMMinMaxLevelModel.RMSubCategoryList = Helper.FillDropDownList_Empty();

                _oRMMinMaxLevelModel.RMConsumptionDays = 45;
                _oRMMinMaxLevelModel.MinDays = 3;
                _oRMMinMaxLevelModel.MaxDays = 7;
                return View(_oRMMinMaxLevelModel);
            }
            catch (Exception ex)
            {
                return Json("RMMinimumLevelReport " + ex.Message);
            }
        }
        public JsonResult GetSubCategory(int id)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                return Json(_icontract.GetSubCategoryList(id).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSubCategory " + ex.Message);
            }
        }

        public ActionResult RMMinimumLevelReport_Partial(RMMinMaxLevelSearch _Obj)
        {
            try
            {
                List<RMConsumptionDetail> _lstRMConsumptionDetail = _icontract.RMMinimumLevelReport(_Obj).Result;
                return View("_RMMinimumLevelReport", _lstRMConsumptionDetail);
            }
            catch (Exception ex)
            {
                return Json("_RMMinimumLevelReport" + ex.Message);
            }
        }

    }
}
